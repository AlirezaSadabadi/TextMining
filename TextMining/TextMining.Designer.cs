namespace TextMining
{
    partial class TextMining
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TextMining));
            this.gvTextmining = new System.Windows.Forms.DataGridView();
            this.btnTextMining = new System.Windows.Forms.Button();
            this.lblEndTime = new System.Windows.Forms.Label();
            this.lblFinal = new System.Windows.Forms.Label();
            this.lblWordCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.progressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.tboxText = new System.Windows.Forms.RichTextBox();
            this.btnApplyFormat = new System.Windows.Forms.Button();
            this.chbExactlly = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.متنکاویToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItem_Guide = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.gvTextmining)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // gvTextmining
            // 
            this.gvTextmining.AllowUserToOrderColumns = true;
            this.gvTextmining.BackgroundColor = System.Drawing.Color.MintCream;
            this.gvTextmining.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvTextmining.Location = new System.Drawing.Point(12, 29);
            this.gvTextmining.Name = "gvTextmining";
            this.gvTextmining.Size = new System.Drawing.Size(273, 293);
            this.gvTextmining.TabIndex = 2;
            // 
            // btnTextMining
            // 
            this.btnTextMining.BackColor = System.Drawing.Color.MistyRose;
            this.btnTextMining.Location = new System.Drawing.Point(15, 34);
            this.btnTextMining.Name = "btnTextMining";
            this.btnTextMining.Size = new System.Drawing.Size(98, 46);
            this.btnTextMining.TabIndex = 3;
            this.btnTextMining.Text = "کاوش متن فوق";
            this.btnTextMining.UseVisualStyleBackColor = false;
            this.btnTextMining.Click += new System.EventHandler(this.btnTextMining_Click);
            // 
            // lblEndTime
            // 
            this.lblEndTime.AutoSize = true;
            this.lblEndTime.Location = new System.Drawing.Point(19, 19);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.Size = new System.Drawing.Size(13, 13);
            this.lblEndTime.TabIndex = 4;
            this.lblEndTime.Text = "0";
            // 
            // lblFinal
            // 
            this.lblFinal.AutoSize = true;
            this.lblFinal.Location = new System.Drawing.Point(2, 46);
            this.lblFinal.Name = "lblFinal";
            this.lblFinal.Size = new System.Drawing.Size(19, 13);
            this.lblFinal.TabIndex = 5;
            this.lblFinal.Text = "00";
            // 
            // lblWordCount
            // 
            this.lblWordCount.AutoSize = true;
            this.lblWordCount.Location = new System.Drawing.Point(2, 23);
            this.lblWordCount.Name = "lblWordCount";
            this.lblWordCount.Size = new System.Drawing.Size(19, 13);
            this.lblWordCount.TabIndex = 6;
            this.lblWordCount.Text = "00";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "بعد از فیلتراسیون";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(133, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(21, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "کل";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(111, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "مدت زمان";
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.MintCream;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.progressBar1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 326);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(745, 22);
            this.statusStrip1.TabIndex = 10;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // progressBar1
            // 
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.RightToLeftLayout = true;
            this.progressBar1.Size = new System.Drawing.Size(725, 16);
            // 
            // tboxText
            // 
            this.tboxText.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tboxText.Location = new System.Drawing.Point(6, 19);
            this.tboxText.Name = "tboxText";
            this.tboxText.Size = new System.Drawing.Size(421, 140);
            this.tboxText.TabIndex = 1;
            this.tboxText.Text = "";
            // 
            // btnApplyFormat
            // 
            this.btnApplyFormat.BackColor = System.Drawing.Color.AliceBlue;
            this.btnApplyFormat.Enabled = false;
            this.btnApplyFormat.Location = new System.Drawing.Point(7, 30);
            this.btnApplyFormat.Name = "btnApplyFormat";
            this.btnApplyFormat.Size = new System.Drawing.Size(107, 37);
            this.btnApplyFormat.TabIndex = 13;
            this.btnApplyFormat.Text = "اعمال قالب بندی";
            this.btnApplyFormat.UseVisualStyleBackColor = false;
            this.btnApplyFormat.Click += new System.EventHandler(this.btnApplyFormat_Click);
            // 
            // chbExactlly
            // 
            this.chbExactlly.AutoSize = true;
            this.chbExactlly.Location = new System.Drawing.Point(7, 87);
            this.chbExactlly.Name = "chbExactlly";
            this.chbExactlly.Size = new System.Drawing.Size(107, 17);
            this.chbExactlly.TabIndex = 14;
            this.chbExactlly.Text = "دقیقا کلمات لیست";
            this.chbExactlly.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tboxText);
            this.groupBox1.Location = new System.Drawing.Point(291, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(442, 172);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "جعبه متن";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.MintCream;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.متنکاویToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(745, 24);
            this.menuStrip1.TabIndex = 16;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // متنکاویToolStripMenuItem
            // 
            this.متنکاویToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem_Guide});
            this.متنکاویToolStripMenuItem.Name = "متنکاویToolStripMenuItem";
            this.متنکاویToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.متنکاویToolStripMenuItem.Text = "ابزار";
            // 
            // ToolStripMenuItem_Guide
            // 
            this.ToolStripMenuItem_Guide.Name = "ToolStripMenuItem_Guide";
            this.ToolStripMenuItem_Guide.Size = new System.Drawing.Size(102, 22);
            this.ToolStripMenuItem_Guide.Text = "راهنما";
            this.ToolStripMenuItem_Guide.Click += new System.EventHandler(this.ToolStripMenuItemToolStripMenuItem_Guide_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox5);
            this.groupBox2.Controls.Add(this.lblEndTime);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(556, 206);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(177, 115);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "آمار کلی کاوش متن";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblWordCount);
            this.groupBox5.Controls.Add(this.lblFinal);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Controls.Add(this.label2);
            this.groupBox5.Location = new System.Drawing.Point(6, 40);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(165, 69);
            this.groupBox5.TabIndex = 20;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "تعداد کلمات";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnApplyFormat);
            this.groupBox3.Controls.Add(this.chbExactlly);
            this.groupBox3.Location = new System.Drawing.Point(426, 206);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(124, 115);
            this.groupBox3.TabIndex = 18;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "قالب بندی";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnTextMining);
            this.groupBox4.Location = new System.Drawing.Point(291, 206);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(129, 115);
            this.groupBox4.TabIndex = 19;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "کاوش متن";
            // 
            // TextMining
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.ClientSize = new System.Drawing.Size(745, 348);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.gvTextmining);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "TextMining";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "متن کاوی";
            this.Load += new System.EventHandler(this.TextMining_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvTextmining)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView gvTextmining;
        private System.Windows.Forms.Button btnTextMining;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.Label lblFinal;
        private System.Windows.Forms.Label lblWordCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.RichTextBox tboxText;
        private System.Windows.Forms.Button btnApplyFormat;
        private System.Windows.Forms.CheckBox chbExactlly;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem متنکاویToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem_Guide;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ToolStripProgressBar progressBar1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
    }
}

