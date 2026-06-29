namespace VAT_Calculation__Project__3_
{
    partial class Form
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
            amountTxtBox = new TextBox();
            calculateBtn = new Button();
            label3 = new Label();
            listBox1 = new ListBox();
            label4 = new Label();
            label1 = new Label();
            VatTxtBox = new TextBox();
            vatCheck = new CheckBox();
            SuspendLayout();
            // 
            // amountTxtBox
            // 
            amountTxtBox.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            amountTxtBox.Location = new Point(270, 82);
            amountTxtBox.Name = "amountTxtBox";
            amountTxtBox.Size = new Size(125, 27);
            amountTxtBox.TabIndex = 2;
            // 
            // calculateBtn
            // 
            calculateBtn.Location = new Point(301, 178);
            calculateBtn.Name = "calculateBtn";
            calculateBtn.Size = new Size(94, 29);
            calculateBtn.TabIndex = 4;
            calculateBtn.Text = "Calculate";
            calculateBtn.UseVisualStyleBackColor = true;
            calculateBtn.Click += calculateBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(216, 9);
            label3.Name = "label3";
            label3.Size = new Size(179, 31);
            label3.TabIndex = 5;
            label3.Text = "VAT calculation";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 276);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(611, 164);
            listBox1.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(191, 85);
            label4.Name = "label4";
            label4.Size = new Size(73, 19);
            label4.TabIndex = 7;
            label4.Text = "Amount:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(159, 131);
            label1.Name = "label1";
            label1.Size = new Size(105, 19);
            label1.TabIndex = 9;
            label1.Text = "VAT Amount:";
            // 
            // VatTxtBox
            // 
            VatTxtBox.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            VatTxtBox.Location = new Point(270, 128);
            VatTxtBox.Name = "VatTxtBox";
            VatTxtBox.Size = new Size(125, 27);
            VatTxtBox.TabIndex = 8;
            // 
            // vatCheck
            // 
            vatCheck.AutoSize = true;
            vatCheck.Location = new Point(173, 183);
            vatCheck.Name = "vatCheck";
            vatCheck.Size = new Size(117, 24);
            vatCheck.TabIndex = 11;
            vatCheck.Text = "VAT Included";
            vatCheck.UseVisualStyleBackColor = true;
            // 
            // Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(638, 453);
            Controls.Add(vatCheck);
            Controls.Add(label1);
            Controls.Add(VatTxtBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(listBox1);
            Controls.Add(calculateBtn);
            Controls.Add(amountTxtBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form";
            ShowIcon = false;
            Text = "VAT Calculation [Project #3]";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox amountTxtBox;
        private Button calculateBtn;
        private Label label3;
        private ListBox listBox1;
        private Label label4;
        private Label label1;
        private TextBox VatTxtBox;
        private CheckBox vatCheck;
    }
}
