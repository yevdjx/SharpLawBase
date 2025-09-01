namespace LawBase
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.comboBoxLaws = new System.Windows.Forms.ComboBox();
            this.listBoxArticles = new System.Windows.Forms.ListBox();
            this.textBoxParagraphCount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // comboBoxLaws
            // 
            this.comboBoxLaws.Font = new System.Drawing.Font("Bahnschrift Condensed", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBoxLaws.FormattingEnabled = true;
            this.comboBoxLaws.Location = new System.Drawing.Point(12, 232);
            this.comboBoxLaws.Name = "comboBoxLaws";
            this.comboBoxLaws.Size = new System.Drawing.Size(561, 30);
            this.comboBoxLaws.TabIndex = 0;
            this.comboBoxLaws.SelectedIndexChanged += new System.EventHandler(this.comboBoxLaws_SelectedIndexChanged_1);
            // 
            // listBoxArticles
            // 
            this.listBoxArticles.Font = new System.Drawing.Font("Bahnschrift Condensed", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxArticles.FormattingEnabled = true;
            this.listBoxArticles.HorizontalScrollbar = true;
            this.listBoxArticles.ItemHeight = 24;
            this.listBoxArticles.Location = new System.Drawing.Point(12, 342);
            this.listBoxArticles.Name = "listBoxArticles";
            this.listBoxArticles.Size = new System.Drawing.Size(593, 244);
            this.listBoxArticles.TabIndex = 1;
            this.listBoxArticles.SelectedIndexChanged += new System.EventHandler(this.listBoxArticles_SelectedIndexChanged_1);
            // 
            // textBoxParagraphCount
            // 
            this.textBoxParagraphCount.Font = new System.Drawing.Font("Bahnschrift SemiBold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxParagraphCount.Location = new System.Drawing.Point(755, 329);
            this.textBoxParagraphCount.Name = "textBoxParagraphCount";
            this.textBoxParagraphCount.Size = new System.Drawing.Size(100, 41);
            this.textBoxParagraphCount.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bahnschrift SemiBold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 175);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 34);
            this.label1.TabIndex = 3;
            this.label1.Text = "Законы";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift SemiBold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 292);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 34);
            this.label2.TabIndex = 4;
            this.label2.Text = "Статьи";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bahnschrift SemiBold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(716, 234);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(166, 68);
            this.label3.TabIndex = 5;
            this.label3.Text = "Кол-во\r\nподпунктов";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackgroundImage = global::LawBase.Properties.Resources.ss;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(929, 609);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxParagraphCount);
            this.Controls.Add(this.listBoxArticles);
            this.Controls.Add(this.comboBoxLaws);
            this.Name = "Form1";
            this.Text = "Законы 149ФЗ и 152ФЗ!";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxLaws;
        private System.Windows.Forms.ListBox listBoxArticles;
        private System.Windows.Forms.TextBox textBoxParagraphCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

