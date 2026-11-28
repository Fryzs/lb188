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
            lblActions = new System.Windows.Forms.Label();
            lblPayers = new System.Windows.Forms.Label();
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
            listBoxTaxPayers.Location = new System.Drawing.Point(20, 38);
            listBoxTaxPayers.Name = "listBoxTaxPayers";
            listBoxTaxPayers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            listBoxTaxPayers.Size = new System.Drawing.Size(380, 274);
            listBoxTaxPayers.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(420, 38);
            button1.Name = "button1";
            button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            button1.Size = new System.Drawing.Size(200, 36);
            button1.TabIndex = 1;
            button1.Text = "Додати фізичну особу";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(420, 80);
            button2.Name = "button2";
            button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            button2.Size = new System.Drawing.Size(200, 36);
            button2.TabIndex = 3;
            button2.Text = "Додати підприємця";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(420, 122);
            button3.Name = "button3";
            button3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            button3.Size = new System.Drawing.Size(200, 36);
            button3.TabIndex = 5;
            button3.Text = "Додати компанію";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(420, 196);
            button4.Name = "button4";
            button4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            button4.Size = new System.Drawing.Size(200, 36);
            button4.TabIndex = 7;
            button4.Text = "Розрахувати податок";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new System.Drawing.Point(420, 238);
            button5.Name = "button5";
            button5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            button5.Size = new System.Drawing.Size(200, 36);
            button5.TabIndex = 9;
            button5.Text = "Перевірити пільги";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // lblPayers
            // 
            lblPayers.AutoSize = true;
            lblPayers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblPayers.Location = new System.Drawing.Point(20, 16);
            lblPayers.Name = "lblPayers";
            lblPayers.Text = "Платники податків";
            // 
            // lblActions
            // 
            lblActions.AutoSize = true;
            lblActions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblActions.Location = new System.Drawing.Point(420, 16);
            lblActions.Name = "lblActions";
            lblActions.Text = "Дії";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(640, 332);
            Controls.Add(lblActions);
            Controls.Add(lblPayers);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBoxTaxPayers);
            Name = "Form1";
            Text = "Податкова система";
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Label lblActions;
        private System.Windows.Forms.Label lblPayers;

        private ListBox listBoxTaxPayers;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}
