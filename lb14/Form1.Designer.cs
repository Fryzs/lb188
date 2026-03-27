namespace lb14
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
            listBoxTaxPayers = new ListBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // listBoxTaxPayers
            // 
            listBoxTaxPayers.FormattingEnabled = true;
            listBoxTaxPayers.ItemHeight = 15;
            listBoxTaxPayers.Location = new Point(171, 82);
            listBoxTaxPayers.Name = "listBoxTaxPayers";
            listBoxTaxPayers.Size = new Size(316, 94);
            listBoxTaxPayers.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(57, 222);
            button1.Name = "button1";
            button1.Size = new Size(96, 47);
            button1.TabIndex = 1;
            button1.Text = "Додати фізичну особу";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(159, 222);
            button2.Name = "button2";
            button2.Size = new Size(110, 47);
            button2.TabIndex = 3;
            button2.Text = "Додати підприємця";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(275, 222);
            button3.Name = "button3";
            button3.Size = new Size(107, 47);
            button3.TabIndex = 5;
            button3.Text = "Додати компанію";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(388, 222);
            button4.Name = "button4";
            button4.Size = new Size(88, 47);
            button4.TabIndex = 7;
            button4.Text = "Розрахувати податок";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(482, 222);
            button5.Name = "button5";
            button5.Size = new Size(91, 47);
            button5.TabIndex = 9;
            button5.Text = "Перевірити пільги";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBoxTaxPayers);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxTaxPayers;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}
