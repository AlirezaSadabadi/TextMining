using System;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace TextMining
{
    public class StemmerDFA
    {
        private HashSet<string> _words;

        //public StemmerDFA() : this(File.path("~/Class/Textmining/Data/words.dat"))
        public StemmerDFA() : this(Path.Combine(Environment.CurrentDirectory,"Class/Textmining/Data/words.dat"))
        {

        }

        public StemmerDFA(string wordsFile)
        {
            this._words = new HashSet<string>();
            foreach (var line in File.ReadLines(wordsFile))
                this._words.Add(line.Trim());
        }
        //برای زمانی که کلمه ترکیبی از دو واژه باشد به طول واژه اول برای ریشه یابی بهتر، نیاز است برای همین از کاراکتر
        //firstPartLength
        //استفاده شده است. همچنین باید مشخص شود که کلمه ترکیبی است یا خیر که به این منظور از کاراکتر
        //nGram
        //استفاده شده است
        public string Stem(string word)
        {
            //حالت پیش فرض 4 است که نال می باشد
            //در حقیقت در این حالت کلمه به حالت قبل از حذف کاراکتر برمی گردد
            //از استیت برای کامپایل، دیباگ و جستجو در کد استفاده شده است
            //و استفاده در خروجی ندارد
            int state = 4;
            string wordBeforeStem = string.Empty,
                tempWord = string.Empty;
            //حلقه تا زمانی که طول کلمه بیشتر از یک کاراکتر و تک واژه باشد
            //یا کلمه دو واژه بوده و طول آن بیشتر از طول واژه اول به اضافه نیم فاصله و 3 حرف اول واژه دوم باشد
            //و هنوز کلمه قابلیت حذف کاراکتر را داشته باشد
            //و از کلمه یک ریشه بامعنا به دست آید
            //ادامه خواهد یافت
            while (word.Length > 1 && word != wordBeforeStem && !this._words.Contains(word))
            {
                //اگر در طول دو توالی از حلقه، کلمه تغییری نیابد از حلقه توسط متغیر زیر خارج می شویم
                wordBeforeStem = word;

                //حذف همزه از انتهای کلمه مانند انشاء
                if (word.EndsWith("ٔ"))
                {
                    state = 24;
                    word = CutLastChar(word);
                }
                else if (word.EndsWith("ن"))
                {
                    //دلیل استفاده از متغیر موقت، به این دلیل است که اگر به حالت نال
                    //رسیدیم کلمه را به حالت قبل از حذف کاراکتر برگردانیم برای مثال کلمه مومن
                    //اگر ن حذف شود تبدیل می شود به موم، بنابراین باید بتواند مجددا به کلمه مومن بازگردد
                    tempWord = word;
                    word = CutLastChar(word);
                    state = 1;
                    switch (word[word.Length - 1])
                    {
                        case 'ا':
                            state = 5;                            
                            word = CutLastChar(word);
                            if (!_words.Contains(word))
                            {
                                switch (word[word.Length - 1])
                                {
                                    case 'گ':
                                        state = 25;
                                        word = CutLastChar(word);
                                        word = word + "ه";
                                        break;
                                    case 'ت':
                                        state = 8;
                                        word = CutLastChar(word);
                                        break;
                                    case 'ش':
                                        state = 9;
                                        word = CutLastChar(word);
                                        break;
                                    case 'م':
                                        state = 10;
                                        word = CutLastChar(word);
                                        break;
                                }
                            }
                            break;
                        //case 'و':
                        //    state = 11;
                        //    word = CutLastChar(word);
                        //    break;
                        case 'ی':
                            //state = 12;                            
                            word = CutLastChar(word);
                            if (word[word.Length - 1] == 'ر')
                            {
                                state = 15;
                                word = CutLastChar(word);
                                if (word[word.Length - 1] == 'ت')
                                {
                                    state = 16;
                                    word = CutLastChar(word);
                                }
                                else
                                {
                                    state = 4;
                                    word = tempWord;
                                }
                            }
                            else
                            {
                                state = 4;
                                word = tempWord;
                            }
                            break;
                        default:
                            state = 4;
                            word = tempWord;
                            break;
                    }
                }
                else if (word.EndsWith("ت"))
                {
                    state = 2;
                    word = CutLastChar(word);
                    if (word.EndsWith("ا"))
                    {
                        state = 6;
                        word = CutLastChar(word);
                    }
                }
                else if (word.EndsWith("ا"))
                {
                    state = 3;
                    tempWord = word;
                    word = CutLastChar(word);
                    if (word.EndsWith("ه"))
                    {
                        state = 7;
                        word = CutLastChar(word);
                    }
                    else
                    {
                        state = 4;
                        word = tempWord;
                    }
                }
                else if (word.EndsWith("ر"))
                {
                    state = 17;
                    tempWord = word;
                    word = CutLastChar(word);
                    if (word.EndsWith("ت"))
                    {
                        state = 18;
                        word = CutLastChar(word);
                    }
                    else
                    {
                        word = tempWord;
                        state = 4;
                    }
                }
                else if (word.EndsWith("ی"))
                {
                    state = 20;
                    word = CutLastChar(word);
                    if (this._words.Contains(word))
                        return word;
                    switch (word[word.Length - 1])
                    {
                        case 'ی':
                            state = 21;
                            word = CutLastChar(word);
                            break;
                        case 'ا':
                            state = 22;
                            //حل مشکل واژه "مسئله‌ای" و "منطقه‌ای" در عین حال حذف "های" از پایان واژه ها
                            //به همین دلیل است که در خط بعد فقط یک کاراکتر حذف کرده ایم و تریم نیم فاصله
                            //را انجام نداده ایم
                            word = word.Substring(0, word.Length - 1);
                            if (word.EndsWith("ه"))
                            {
                                word = CutLastChar(word);
                                state = 28;
                            }
                            else
                            {
                                word = word.Trim('‌').Trim('‏');
                            }
                            break;
                        case 'ئ':
                            state = 23;
                            word = CutLastChar(word);
                            break;
                    }
                }
                else
                {
                    switch (word[word.Length - 1])
                    {
                        case 'ء':
                            state = 24;
                            word = CutLastChar(word);
                            break;
                        case 'ش':
                            word = CutLastChar(word);
                            state = 14;
                            if (word.EndsWith("ا"))
                            {
                                word = CutLastChar(word);
                                state = 27;
                            }
                            break;
                        case 'م':
                            word = CutLastChar(word);
                            state = 13;
                            if (word.EndsWith("ا"))
                            {
                                word = CutLastChar(word);
                                state = 26;
                            }
                            break;
                        case 'ۀ':
                            state = 0;
                            word = CutLastChar(word) + "ه";
                            break;
                    }
                }
            }

            return word;
        }
        private string CutLastChar(string word)
        {
            if (word.Length > 1)
            {
                word = word.Substring(0, word.Length - 1).Trim('‌').Trim('‏');//تریم ها، نیم فاصله کد 8204 و 8207 را پاک می کنند
            }
            return word;
        }
    }
}