using System;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace TextMining
{
    public class Stemmer
    {
        private HashSet<string> _words;

        //public Stemmer(): this(HttpContext.Current.Server.MapPath("~/Class/Textmining/Data/words.dat"))
        public Stemmer() : this(Path.Combine(Environment.CurrentDirectory,"/Class/Textmining/Data/words.dat"))
        {

        }

        public Stemmer(string wordsFile)
        {
            this._words = new HashSet<string>();
            foreach (var line in File.ReadLines(wordsFile))
                this._words.Add(line.Trim());
        }

        private string[] _ends = new string[] {
            "ات", "ان", "ترین", "تر", "م", "ت", "ش", "یی", "ی", "ئ", "ها", "ٔ", "ا", //
        };

        public string Stem(string word)
        {
            foreach (var end in this._ends)
            {
                //word.Length!=1
                //قسمت دوم شرط که در خط بالا نیز آورده شده است
                //برای این است که کلماتی مانند ایشان که تمامی کاراکترهایش حذف می شود
                //ایجاد خطا نکند
                if (word.EndsWith(end) && word.Length != 1)
                {
                    word = word.Substring(0, word.Length - end.Length).Trim('‌').Trim('‏');
                    if (this._words.Contains(word))
                        return word;
                }
            }

            if (word.EndsWith("ۀ"))
                word = word.Substring(0, word.Length - 1) + "ه";

            return word;
        }
    }
}