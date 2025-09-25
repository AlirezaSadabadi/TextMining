using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextMining
{
    public partial class TextMining : Form
    {
        private HashSet<string> _words;
        private List<string> final = new List<string>();
        //public TextMining() : this(HttpContext.Current.Server.MapPath("~/Class/Textmining/Data/words.dat"))
        public TextMining() : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Class/Textmining/Data/words.dat"))
        {
            InitializeComponent();            
        }
        public TextMining(string wordsFile)
        {
            this._words = new HashSet<string>();
            foreach (var line in File.ReadLines(wordsFile))
                this._words.Add(line.Trim());
        }

        private async void btnTextMining_Click(object sender, EventArgs e)
        {
            try
            {
                btnApplyFormat.Enabled = false;
                if (!string.IsNullOrWhiteSpace(tboxText.Text))
                {
                    Application.UseWaitCursor = true;
                    lblEndTime.Text = "";
                    lblFinal.Text = "";
                    lblWordCount.Text = "";

                    progressBar1.Maximum = 100;
                    progressBar1.Step = 1;

                    var progress = new Progress<int>(v =>
                    {
                            // This lambda is executed in context of UI thread,
                            // so it can safely update form controls                        
                            progressBar1.Value = v;
                    });
                    await Task.Run(() => funTextMining(progress));
                }
                else
                {
                    MessageBox.Show("لطفا ابتدا متنی را داخل جعبه متن وارد کنید", "جعبه متن نباید خالی باشد");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطای کد 201 رخ داده است.");
            }
            finally
            {
                Application.UseWaitCursor = false;
            }
        }
        protected void funTextMining(IProgress<int> progress)
        {
            var startTime = DateTime.Now.TimeOfDay;
            string nGram = string.Empty,
                text = string.Empty;
            try
            {
                final.Clear();

                Invoke(new Action(() =>
                {
                    text = tboxText.Text;
                    btnTextMining.Enabled = false;
                }));
                //نرمال سازی متن
                Normalizer normalizer = new Normalizer();
                string normalizeText = normalizer.Run(text);

                //استخراج واژه ها از جملات
                WordTokenizer wordTokenizer = new WordTokenizer();
                List<string> tokens = wordTokenizer.Tokenize(normalizeText);

                //حذف پیشوندها و پسوندها از تک تک واژه ها و اعمال لیست استاپ وردز
                string lemmatizeToken1 = string.Empty,
                    lemmatizeToken2 = string.Empty,
                    finalWord = string.Empty;

                Lemmatizer lemmatizer = new Lemmatizer();

                //برای مواقعی که علاوه بر کلمات 2 بخشی، می خواهیم کلمات 3 بخشی را هم در بیاوریم
                //for (int i = 0; i < tokens.Count; i++)
                //{
                //    if (i < tokens.Count - 2)
                //    {
                //        finalWord = (tokens[i] + "‌" + tokens[i + 1] + "‌" +tokens[i+2]).TrimStart('‌');
                //        if (_words.Contains(finalWord))
                //        {
                //            i+=2;
                //        }
                //        else
                //        {
                //            finalWord = (tokens[i] + "‌" + tokens[i + 1]).TrimStart('‌');
                //            if (_words.Contains(finalWord))
                //            {
                //                i++;
                //            }
                //            else
                //            {
                //                finalWord = lemmatizer.Lemmatize(tokens[i]);
                //            }
                //        }
                //    }
                //    else if (i < tokens.Count - 1)
                //    {
                //        finalWord = (tokens[i] + "‌" + tokens[i + 1]).TrimStart('‌');
                //        if (_words.Contains(finalWord))
                //        {
                //            i++;
                //        }
                //        else
                //        {
                //            finalWord = lemmatizer.Lemmatize(tokens[i]);
                //        }
                //    }
                //    else
                //    {
                //        finalWord = lemmatizer.Lemmatize(tokens[i]);
                //    }
                //    if (!string.IsNullOrWhiteSpace(finalWord))
                //    {
                //        final.Add(finalWord);
                //    }
                //    finalWord = string.Empty;
                //}

                //برای مواقعی که حداکثر کلمات 2 بخشی را می خواهیم در بیاوریم
                for (int i = 0; i < tokens.Count; i++)
                {
                    if (i < tokens.Count - 1)
                    {
                        finalWord = (tokens[i] + "‌" + tokens[i + 1]).TrimStart('‌');
                        if (_words.Contains(finalWord))
                        {
                            i++;
                        }
                        else
                        {
                            finalWord = lemmatizer.Lemmatize(tokens[i]);
                        }
                    }
                    else
                    {
                        finalWord = lemmatizer.Lemmatize(tokens[i]);
                    }
                    if (!string.IsNullOrWhiteSpace(finalWord))
                    {
                        final.Add(finalWord);
                    }
                    finalWord = string.Empty;
                    if (progress != null)
                        progress.Report((i + 1) * 100 / tokens.Count);
                }

                //برای مواقعی که فقط کلمات تک بخشی مدنظر است
                //البته کلمات دو بخشی و بیشتر که به صورت صحیح و با رعایت نیم فاصله
                //تایپ شده باشند نیز پیدا می شوند اما برای زمانی که 
                //نیم فاصله رعایت نشده باشد بهتر است از الگوریتم بالایی استفاده شود
                //foreach (var token in tokens)
                //{
                //    lemmatizeToken = lemmatizer.Lemmatize(token,out inDic);
                //    if (!string.IsNullOrWhiteSpace(lemmatizeToken))
                //    {
                //        final.Add(lemmatizeToken);
                //    }
                //}

                //چون از مالتی ترد برای پروگرس بار استفاده کردم بنابراین برای ایجاد ترد سیف
                //از لامبدا اکسپرشن زیر بهره بردم
                Invoke(new Action(() =>
                {
                    //برای زمانی که تعداد کلمات را می خواهیم
                    var finalGroupByOrderList = final.GroupBy(z => z).Select(x => new { واژه = x.Key, تعداد = x.Count() }).OrderByDescending(x => x.تعداد).ToList();
                    gvTextmining.DataSource = finalGroupByOrderList;
                    //برای زمانی که تک تک کلمات را به ترتیب می خواهیم
                    //gvTextmining.DataSource = final;
                    //محاسبه زمان پردازش
                    var endTime = DateTime.Now.TimeOfDay;
                    lblEndTime.Text = (endTime - startTime).ToString("hh\\:mm\\:ss\\.f", CultureInfo.InvariantCulture);
                    //تعداد کل کلمات پردازش شده
                    lblWordCount.Text = tokens.Count().ToString();
                    //تعداد کلمات نهایی و به درد بخور برای آمارگیری
                    //پس از عبور از فیلتر استاپ وردز و برگردان کلمات به ریشه آنها
                    lblFinal.Text = final.Count.ToString();
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطای کد 202 رخ داده است.");
            }
            finally
            {
                Invoke(new Action(() =>
                {
                    btnApplyFormat.Enabled = true;
                    btnTextMining.Enabled = true;
                }));
            }
        }

        private List<int> AllIndexesOf(string str, string value)
        {
            List<int> indexes = new List<int>();
            for (int index = 0; ; index += value.Length)
            {
                index = str.IndexOf(value, index);
                if (index == -1)
                    return indexes;
                if (!chbExactlly.Checked)
                {
                    //
                    if (index == 0)
                    {
                        indexes.Add(index);
                    }
                    else if (str[index - 1] == ' ')
                    {
                        indexes.Add(index);
                    }
                }
                else
                {
                    //
                    if (index == 0 && str[value.Length] == ' ')
                    {
                        indexes.Add(index);
                    }
                    else if (str[index - 1] == ' ' && index + value.Length == str.Length)
                    {
                        indexes.Add(index);
                    }
                    else if (str[index - 1] == ' ' && str[index + value.Length] == ' ')
                    {
                        indexes.Add(index);
                    }
                }
            }
        }


        private void TextMining_Load(object sender, EventArgs e)
        {
            //gvTextmining.DataSource = "";
            //gvTextmining.Refresh();
            lblEndTime.Text = "";
            lblFinal.Text = "";
            lblWordCount.Text = "";
            this.ActiveControl = tboxText;
        }
        //بسته شدن برنامه با کلید
        //Esc
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void funSetFontSize(string word, int fontSize)
        {
            string txt = string.Empty;
            try
            {
                Invoke(new Action(() =>
                {
                    txt = tboxText.Text;
                }));
                List<int> indexes = AllIndexesOf(txt, word);
                if (indexes.Any())
                {
                    foreach (var index in indexes)
                    {
                        Invoke(new Action(() =>
                        {
                            tboxText.Select(index, word.Length);
                            tboxText.SelectionFont = new Font("Microsoft Sans Serif", fontSize);
                        }));
                    }
                }
                indexes.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطای کد 203 رخ داده است.");
            }
        }

        private async void btnApplyFormat_Click(object sender, EventArgs e)
        {
            try
            {
                Application.UseWaitCursor = true;
                btnTextMining.Enabled = false;
                //برای این است که قبل از فرمت دهی یکبار فرمت دهی قبلی به حالت پیش فرض برگردد
                tboxText.Text = tboxText.Text.ToString();

                progressBar1.Maximum = 100;
                progressBar1.Step = 1;

                var progress = new Progress<int>(v =>
                {
                    // This lambda is executed in context of UI thread,
                    // so it can safely update form controls
                    progressBar1.Value = v;
                });

                await Task.Run(() => funApplyFormat(progress));
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطای کد 204 رخ داده است.");
            }
            finally
            {
                Application.UseWaitCursor = false;
            }
        }
        private void funApplyFormat(IProgress<int> progress)
        {
            var finalGroupByOrderList = final.GroupBy(z => z).Select(x => new { word = x.Key, count = x.Count(), length = x.Key.Length }).OrderBy(x => x.length).ToList();
            int i = 0,
                distinctCount = 0,
                maxCount = 0,
                counter = 0;
            Invoke(new Action(() =>
            {
                btnApplyFormat.Enabled = false;
            }));
            try
            {
                distinctCount = finalGroupByOrderList.Select(z => z.count).Distinct().Count();
                if (distinctCount > 0)
                {
                    maxCount = finalGroupByOrderList.Select(z => z.count).Max();
                    counter = distinctCount;
                    for (i = 0; i < finalGroupByOrderList.Count(); i++)
                    {
                        if (distinctCount <= 52)
                        {
                            if (maxCount + 7 <= 60)
                            {
                                funSetFontSize(finalGroupByOrderList[i].word, finalGroupByOrderList[i].count + 7);
                            }
                            else
                            {
                                int a = maxCount / 52 + 1;
                                //funSetFontSize(finalGroupByOrderList[i].word, Convert.ToInt32(Math.Round(Math.Log(finalGroupByOrderList[i].count, a))) + 8);
                                funSetFontSize(finalGroupByOrderList[i].word, Convert.ToInt32(Math.Floor((double)finalGroupByOrderList[i].count / a)) + 8);
                            }
                        }
                        else
                        {
                            int a = 1;
                            if (maxCount + 7 <= 60)
                            {
                                a = distinctCount / 52 + 1;
                            }
                            else
                            {
                                a = maxCount / 52 + 1;
                            }
                            //funSetFontSize(finalGroupByOrderList[i].word, Convert.ToInt32(Math.Round(Math.Log(finalGroupByOrderList[i].count, a))) + 8);
                            funSetFontSize(finalGroupByOrderList[i].word, Convert.ToInt32(Math.Floor((double)finalGroupByOrderList[i].count / a)) + 8);

                            //int a = distinctCount / 52;
                            //if (maxCount+7<=60)
                            //{
                            //    for (int j = 0; j <= a; j++)
                            //    {
                            //        funSetFontSize(finalGroupByOrderList[i].word, finalGroupByOrderList[i].count + 7);
                            //        i++;
                            //    }
                            //    i--;
                            //}
                            //else
                            //{
                            //    for (int j = 0; j <= a; j++)
                            //    {
                            //        funSetFontSize(finalGroupByOrderList[i].word, Convert.ToInt32(Math.Round(Math.Log(finalGroupByOrderList[i].count,10))) + 8);
                            //        i++;
                            //    }
                            //    i--;
                            //}
                        }
                        if (progress != null)
                            progress.Report((i + 1) * 100 / finalGroupByOrderList.Count());
                    }
                }
                else
                {
                    MessageBox.Show("اعمال قالب بندی انجام نشد زیرا لیست فراوانی تشکیل نگردیده است.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطای کد 205 رخ داده است.");
            }
            finally
            {
                Invoke(new Action(() =>
                {
                    btnApplyFormat.Enabled = true;
                    btnTextMining.Enabled = true;
                }));
            }
        }

        private void ToolStripMenuItemToolStripMenuItem_Guide_Click(object sender, EventArgs e)
        {
            Guide obj = new Guide();
            obj.Show();
        }
    }
}
