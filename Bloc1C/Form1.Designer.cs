namespace Bloc1C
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
        protected override void Dispose (bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose( );
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent ()
        {
            listBox1 = new ListBox( );
            textBox1 = new TextBox( );
            numericUpDown1 = new NumericUpDown( );
            numericUpDown2 = new NumericUpDown( );
            textBox2 = new TextBox( );
            label1 = new Label( );
            label2 = new Label( );
            label3 = new Label( );
            label4 = new Label( );
            button1 = new Button( );
            button2 = new Button( );
            label5 = new Label( );
            button3 = new Button( );
            listBox2 = new ListBox( );
            numericUpDown3 = new NumericUpDown( );
            ((System.ComponentModel.ISupportInitialize) numericUpDown1).BeginInit( );
            ((System.ComponentModel.ISupportInitialize) numericUpDown2).BeginInit( );
            ((System.ComponentModel.ISupportInitialize) numericUpDown3).BeginInit( );
            SuspendLayout( );
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(385, 6);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(403, 444);
            listBox1.TabIndex = 0;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(646, 436);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(208, 27);
            textBox1.TabIndex = 1;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(27, 129);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(233, 27);
            numericUpDown1.TabIndex = 2;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(27, 76);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(233, 27);
            numericUpDown2.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(404, 436);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(208, 27);
            textBox2.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, -4);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 5;
            label1.Text = "рост";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 53);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 6;
            label2.Text = "возраст";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 106);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 7;
            label3.Text = "вес тела";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 156);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 8;
            label4.Text = "P(fit or fat)";
            // 
            // button1
            // 
            button1.Location = new Point(27, 230);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 9;
            button1.Text = "добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(141, 230);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 10;
            button2.Text = "удалить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(90, 370);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 11;
            label5.Text = "label5";
            // 
            // button3
            // 
            button3.Location = new Point(31, 319);
            button3.Name = "button3";
            button3.Size = new Size(179, 29);
            button3.TabIndex = 12;
            button3.Text = "подсчет среднего Q";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Items.AddRange(new object [ ] { "fit", "fat" });
            listBox2.Location = new Point(20, 189);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(215, 24);
            listBox2.TabIndex = 13;
            // 
            // numericUpDown3
            // 
            numericUpDown3.Location = new Point(27, 23);
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(233, 27);
            numericUpDown3.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(numericUpDown3);
            Controls.Add(listBox2);
            Controls.Add(button3);
            Controls.Add(label5);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(numericUpDown2);
            Controls.Add(numericUpDown1);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize) numericUpDown1).EndInit( );
            ((System.ComponentModel.ISupportInitialize) numericUpDown2).EndInit( );
            ((System.ComponentModel.ISupportInitialize) numericUpDown3).EndInit( );
            ResumeLayout(false);
            PerformLayout( );
        }

        #endregion

        private ListBox listBox1;
        private TextBox textBox1;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numericUpDown2;
        private TextBox textBox2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
        private Button button2;
        private Label label5;
        private Button button3;
        private ListBox listBox2;
        private NumericUpDown numericUpDown3;
    }
}
