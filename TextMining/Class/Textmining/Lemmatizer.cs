using System;
using System.Web;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TextMining
{
    public class Lemmatizer
    {
        //
        // Fields
        //

        #region Fields
        private Hashtable _verbs;
        private HashSet<string> _words;
        private HashSet<string> _stopWords;
        #endregion





        //
        // Constructors
        //

        #region Constructors
        //public Lemmatizer() : this(HttpContext.Current.Server.MapPath("~/Class/Textmining/Data/words.dat"), HttpContext.Current.Server.MapPath("~/Class/Textmining/Data/verbs.dat"), HttpContext.Current.Server.MapPath("~/Class/Textmining/Data/StopWords.dat"), true) { }
        //public Lemmatizer(bool joinedVerbParts) : this(HttpContext.Current.Server.MapPath("~/Class/Textmining/Data/words.dat"), HttpContext.Current.Server.MapPath("~/Class/Textmining/Data/verbs.dat"), HttpContext.Current.Server.MapPath("~/Class/Textmining/Data/StopWords.dat"), joinedVerbParts) { }
        public Lemmatizer() : this(Path.Combine(Environment.CurrentDirectory,"Class/Textmining/Data/words.dat"), Path.Combine(Environment.CurrentDirectory, "Class/Textmining/Data/verbs.dat"), Path.Combine(Environment.CurrentDirectory, "Class/Textmining/Data/StopWords.dat"), true) { }
        public Lemmatizer(bool joinedVerbParts) : this(Path.Combine(Environment.CurrentDirectory, "Class/Textmining/Data/words.dat"), Path.Combine(Environment.CurrentDirectory, "Class/Textmining/Data/verbs.dat"), Path.Combine(Environment.CurrentDirectory, "Class/Textmining/Data/StopWords.dat"), true) { }
        public Lemmatizer(string wordsFile, string verbsFile, string stopWordsFile) : this(wordsFile, verbsFile, stopWordsFile, true) { }
        public Lemmatizer(string wordsFile, string verbsFile, string stopWordsFile, bool joinedVerbParts)
        {
            this._words = new HashSet<string>();
            foreach (var line in File.ReadLines(wordsFile))
                this._words.Add(line.Trim());

            this._stopWords = new HashSet<string>();
            foreach (var line in File.ReadLines(stopWordsFile))
                this._stopWords.Add(line.Trim());

            WordTokenizer tokenizer = new WordTokenizer(verbsFile);

            var pureVerbs = new List<string>(File.ReadAllLines(verbsFile).Reverse());

            this._verbs = new Hashtable();
            this._verbs.Add("است", "#است");
            pureVerbs.ForEach(verb =>
            {
                Conjugations(verb).ForEach(tense =>
                {
                    if (!this._verbs.ContainsKey(tense))
                        this._verbs.Add(tense, verb);
                });
            });

            if (joinedVerbParts)
            {
                pureVerbs.ForEach(verb =>
                {
                    var bon = verb.Split('#')[0];
                    tokenizer.AfterVerbs.ToList().ForEach(afterVerb =>
                    {
                        this._verbs.Add(bon + "ه " + afterVerb, verb);
                        this._verbs.Add("ن" + bon + "ه " + afterVerb, verb);
                    });
                    tokenizer.BeforeVerbs.ToList().ForEach(beforeVerb =>
                    {
                        this._verbs.Add(beforeVerb + " " + bon, verb);
                    });
                });
            }
        }
        #endregion




        //
        // API
        //
        //برای زمانی که کلمه ترکیبی از دو واژه باشد به طول واژه اول برای ریشه یابی بهتر، نیاز است برای همین از کاراکتر
        //firstPartLength
        //استفاده شده است. همچنین باید مشخص شود که کلمه ترکیبی است یا خیر که به این منظور از کاراکتر
        //nGram
        //استفاده شده است    
        //کاراکتر
        //inDic    
        //هم برای این استفاده شده است که متوجه شویم آیا کلمه مرکب در فرهنگ لغات خودمان وجود دارد
        public string Lemmatize(string word)
        {
            return Lemmatize(word,"");
        }
        public string Lemmatize(string word, string pos)
        {
            if (this._stopWords.Contains(word))
            {
                return "";
            }

            //if (pos.Length == 0 && this._words.Contains(word))
            if (this._words.Contains(word))
            {
                return word;
            }

            //if ((pos.Length == 0 || pos.Equals("V")) && this._verbs.ContainsKey(word))
            if (this._verbs.ContainsKey(word))
            {
                //Scenario1
                //برای زمانی که می خواهیم فقط افعالی که زیادی در جمله می آیند را حذف کنیم مثل شدن، داشتن
                //اما مابقی افعال را برای شمارش به حساب بیاوریم
                //if (this._stopWords.Contains(_verbs[word].ToString()))
                //    return "";
                //else
                //    return this._verbs[word].ToString();

                //Scenario2
                //برای زمانی که می خواهیم تمام افعال حذف شوند
                return "";

                //Scenario3
                //برای زمانی که می خواهیم تمامی افعال شمرده شوند
                //return this._verbs[word].ToString();
            }

            //چون الگوریتم از
            //pos
            //استفاده نمیکنه، سه بخش زیر کامنت گردید
            //if (pos.StartsWith("AJ") && word[word.Length - 1] == 'ی')
            //    return word;

            //if (pos.Equals("PRO"))
            //    return word;

            //if (this._words.Contains(word))
            //    return word;

            var stem = new StemmerDFA().Stem(word);
            if (this._stopWords.Contains(stem))
            {
                return "";
            }
            else if (this._words.Contains(stem))
            {
                return stem;
            }

            return word;
        }

        public List<string> Conjugations(string verb)
        {
            List<string> ends = new List<string>(new string[] { "م", "ی", "", "یم", "ید", "ند" });

            if (verb.Equals("#هست"))
            {
                List<string> conjugate1 = new List<string>();
                List<string> conjugate2 = new List<string>();
                ends.ForEach(end =>
                {
                    conjugate1.Add("هست" + end);
                    conjugate2.Add("نیست" + end);
                });
                return conjugate1.Concat(conjugate2).ToList();
            }

            HashSet<string> conjugates = new HashSet<string>();
            string[] parts = verb.Split(new char[] { '#' }, StringSplitOptions.None);
            string past = parts[0];
            string present = parts[1];

            ends.ForEach(end =>
            {
                string conj = past + end;
                string nconj;

                // pastSimples
                conj = GetRefinement(conj);
                conjugates.Add(conj);
                nconj = GetRefinement(GetNot(conj));
                conjugates.Add(nconj);


                conj = "می‌" + conj;

                // pastImperfects
                conj = GetRefinement(conj);
                conjugates.Add(conj);
                nconj = GetRefinement(GetNot(conj));
                conjugates.Add(nconj);
            });

            ends = new List<string>(new string[] { "ه‌ام", "ه‌ای", "ه", "ه‌ایم", "ه‌اید", "ه‌اند" });

            // pastNarratives
            ends.ForEach(end =>
            {
                string conj = past + end;
                conjugates.Add(GetRefinement(conj));
                conjugates.Add(GetRefinement(GetNot(conj)));
            });

            conjugates.Add(GetRefinement("ب" + present));
            conjugates.Add(GetRefinement("ن" + present));

            if (present.EndsWith("ا") || new string[] { "آ", "گو" }.Contains(present))
                present = present + "ی";

            ends = new List<string>(new string[] { "م", "ی", "د", "یم", "ید", "ند" });

            List<string> presentSimples = new List<string>();
            ends.ForEach(end =>
            {
                string conj = present + end;
                presentSimples.Add(conj);

                conjugates.Add(GetRefinement(conj));
                conjugates.Add(GetRefinement(GetNot(conj)));
            });

            presentSimples.ForEach(item =>
            {
                string conj;

                // presentImperfects
                conj = "می‌" + item;
                conjugates.Add(GetRefinement(conj));
                conjugates.Add(GetRefinement(GetNot(conj)));

                // presentSubjunctives
                conj = "ب" + item;
                conjugates.Add(GetRefinement(conj));

                // presentNotSubjunctives
                conj = "ن" + item;
                conjugates.Add(GetRefinement(conj));
            });

            return conjugates.ToList();
        }




        //
        // Helper Methods
        //

        #region GetRefinement(text)
        /// <summary>
        /// Apply aa refinement
        /// </summary>
        /// <param name="text">input text</param>
        /// <returns>refined text</returns>
        private string GetRefinement(string text)
        {
            return text.Replace("بآ", "بیا").Replace("نآ", "نیا");
        }
        #endregion

        #region GetNot(text)
        private string GetNot(string text)
        {
            return "ن" + text;
        }
        #endregion
    }
}