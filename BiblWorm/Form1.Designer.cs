namespace BiblWorm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            checkBox3 = new CheckBox();
            button1 = new Button();
            checkBox1 = new CheckBox();
            numericUpDown4 = new NumericUpDown();
            numericUpDown3 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            numericUpDown1 = new NumericUpDown();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            tabPage2 = new TabPage();
            checkBox5 = new CheckBox();
            label12 = new Label();
            numericUpDown7 = new NumericUpDown();
            checkBox4 = new CheckBox();
            button3 = new Button();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            numericUpDown6 = new NumericUpDown();
            numericUpDown5 = new NumericUpDown();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            checkBox2 = new CheckBox();
            button2 = new Button();
            richTextBox1 = new RichTextBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown5).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(6, 5);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(331, 382);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Transparent;
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(checkBox3);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(checkBox1);
            tabPage1.Controls.Add(numericUpDown4);
            tabPage1.Controls.Add(numericUpDown3);
            tabPage1.Controls.Add(numericUpDown2);
            tabPage1.Controls.Add(numericUpDown1);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(textBox3);
            tabPage1.Controls.Add(textBox2);
            tabPage1.Controls.Add(textBox1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(323, 354);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Книги";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 255);
            label7.Name = "label7";
            label7.Size = new Size(109, 15);
            label7.TabIndex = 16;
            label7.Text = "Срок пользования";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 214);
            label6.Name = "label6";
            label6.Size = new Size(83, 15);
            label6.TabIndex = 15;
            label6.Text = "Инвентарный";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 181);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 14;
            label5.Text = "Год издания";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 141);
            label4.Name = "label4";
            label4.Size = new Size(54, 15);
            label4.TabIndex = 13;
            label4.Text = "Страниц";
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(187, 293);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(130, 19);
            checkBox3.TabIndex = 12;
            checkBox3.Text = "Возвращает в срок";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(96, 318);
            button1.Name = "button1";
            button1.Size = new Size(83, 23);
            button1.TabIndex = 11;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(22, 293);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(75, 19);
            checkBox1.TabIndex = 10;
            checkBox1.Text = "Наличие";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // numericUpDown4
            // 
            numericUpDown4.Location = new Point(131, 253);
            numericUpDown4.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown4.Name = "numericUpDown4";
            numericUpDown4.Size = new Size(95, 23);
            numericUpDown4.TabIndex = 9;
            // 
            // numericUpDown3
            // 
            numericUpDown3.Location = new Point(107, 215);
            numericUpDown3.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(120, 23);
            numericUpDown3.TabIndex = 8;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(108, 179);
            numericUpDown2.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(120, 23);
            numericUpDown2.TabIndex = 7;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(109, 138);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 102);
            label3.Name = "label3";
            label3.Size = new Size(81, 15);
            label3.TabIndex = 5;
            label3.Text = "Издательство";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 63);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 4;
            label2.Text = "Название";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 23);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 3;
            label1.Text = "Автор";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(108, 96);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(118, 23);
            textBox3.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(108, 58);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(118, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(108, 19);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(118, 23);
            textBox1.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Transparent;
            tabPage2.Controls.Add(checkBox5);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(numericUpDown7);
            tabPage2.Controls.Add(checkBox4);
            tabPage2.Controls.Add(button3);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(numericUpDown6);
            tabPage2.Controls.Add(numericUpDown5);
            tabPage2.Controls.Add(textBox5);
            tabPage2.Controls.Add(textBox4);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(323, 354);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Журналы";
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(173, 224);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(80, 19);
            checkBox5.TabIndex = 13;
            checkBox5.Text = "Подписка";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(27, 186);
            label12.Name = "label12";
            label12.Size = new Size(83, 15);
            label12.TabIndex = 12;
            label12.Text = "Инвентарный";
            // 
            // numericUpDown7
            // 
            numericUpDown7.Location = new Point(156, 178);
            numericUpDown7.Name = "numericUpDown7";
            numericUpDown7.Size = new Size(122, 23);
            numericUpDown7.TabIndex = 11;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(29, 227);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(75, 19);
            checkBox4.TabIndex = 10;
            checkBox4.Text = "Наличие";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(81, 294);
            button3.Name = "button3";
            button3.Size = new Size(88, 23);
            button3.TabIndex = 9;
            button3.Text = "Добавить";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(28, 144);
            label11.Name = "label11";
            label11.Size = new Size(81, 15);
            label11.TabIndex = 8;
            label11.Text = "Дата выпуска";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(28, 102);
            label10.Name = "label10";
            label10.Size = new Size(59, 15);
            label10.TabIndex = 7;
            label10.Text = "Название";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(29, 66);
            label9.Name = "label9";
            label9.Size = new Size(45, 15);
            label9.TabIndex = 6;
            label9.Text = "Номер";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 28);
            label8.Name = "label8";
            label8.Size = new Size(29, 15);
            label8.TabIndex = 5;
            label8.Text = "Том";
            // 
            // numericUpDown6
            // 
            numericUpDown6.Location = new Point(156, 139);
            numericUpDown6.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numericUpDown6.Name = "numericUpDown6";
            numericUpDown6.Size = new Size(122, 23);
            numericUpDown6.TabIndex = 4;
            // 
            // numericUpDown5
            // 
            numericUpDown5.Location = new Point(156, 68);
            numericUpDown5.Name = "numericUpDown5";
            numericUpDown5.Size = new Size(122, 23);
            numericUpDown5.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(157, 103);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(121, 23);
            textBox5.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(156, 27);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(122, 23);
            textBox4.TabIndex = 0;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(455, 366);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(197, 19);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "Сортировать по инвентарному";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(357, 363);
            button2.Name = "button2";
            button2.Size = new Size(93, 23);
            button2.TabIndex = 2;
            button2.Text = "Посмотреть";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(354, 29);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(288, 317);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 411);
            Controls.Add(richTextBox1);
            Controls.Add(button2);
            Controls.Add(checkBox2);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Библиотека";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown7).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown6).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private TabPage tabPage2;
        private NumericUpDown numericUpDown4;
        private NumericUpDown numericUpDown3;
        private NumericUpDown numericUpDown2;
        private NumericUpDown numericUpDown1;
        private CheckBox checkBox3;
        private Button button1;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private Button button2;
        private RichTextBox richTextBox1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label7;
        private TextBox textBox4;
        private TextBox textBox5;
        private NumericUpDown numericUpDown6;
        private NumericUpDown numericUpDown5;
        private Label label8;
        private Label label11;
        private Label label10;
        private Label label9;
        private Button button3;
        private CheckBox checkBox4;
        private Label label12;
        private NumericUpDown numericUpDown7;
        private CheckBox checkBox5;
    }
}