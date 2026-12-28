namespace WinFormsApp1
{
    partial class calculator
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
            firstNumber = new TextBox();
            secondNumber = new TextBox();
            lblResult = new Label();
            textAnswer = new TextBox();
            lblCatagory = new Label();
            cmbCategory = new ComboBox();
            lblOperation = new Label();
            cmbOperation = new ComboBox();
            lblFirstNumber = new Label();
            lblSecondNumber = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // firstNumber
            // 
            firstNumber.Location = new Point(317, 439);
            firstNumber.Name = "firstNumber";
            firstNumber.Size = new Size(182, 31);
            firstNumber.TabIndex = 4;
            firstNumber.TextChanged += textBox1_TextChanged;
            // 
            // secondNumber
            // 
            secondNumber.Location = new Point(595, 439);
            secondNumber.Name = "secondNumber";
            secondNumber.Size = new Size(182, 31);
            secondNumber.TabIndex = 6;
            secondNumber.TextChanged += secondNumber_TextChanged;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(329, 598);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(59, 25);
            lblResult.TabIndex = 9;
            lblResult.Text = "Result";
            // 
            // textAnswer
            // 
            textAnswer.Location = new Point(417, 592);
            textAnswer.Name = "textAnswer";
            textAnswer.Size = new Size(256, 31);
            textAnswer.TabIndex = 8;
            // 
            // lblCatagory
            // 
            lblCatagory.AutoSize = true;
            lblCatagory.Location = new Point(452, 130);
            lblCatagory.Name = "lblCatagory";
            lblCatagory.Size = new Size(169, 25);
            lblCatagory.TabIndex = 10;
            lblCatagory.Text = "Operation Catagory";
            lblCatagory.Click += label4_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(452, 177);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(182, 33);
            cmbCategory.TabIndex = 11;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // lblOperation
            // 
            lblOperation.AutoSize = true;
            lblOperation.Location = new Point(452, 244);
            lblOperation.Name = "lblOperation";
            lblOperation.Size = new Size(143, 25);
            lblOperation.TabIndex = 12;
            lblOperation.Text = "Select Operation";
            lblOperation.Click += label4_Click_1;
            // 
            // cmbOperation
            // 
            cmbOperation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOperation.FormattingEnabled = true;
            cmbOperation.Location = new Point(452, 301);
            cmbOperation.Name = "cmbOperation";
            cmbOperation.Size = new Size(182, 33);
            cmbOperation.TabIndex = 13;
            cmbOperation.SelectedIndexChanged += cmbOperation_SelectedIndexChanged;
            // 
            // lblFirstNumber
            // 
            lblFirstNumber.AutoSize = true;
            lblFirstNumber.Location = new Point(317, 395);
            lblFirstNumber.Name = "lblFirstNumber";
            lblFirstNumber.Size = new Size(115, 25);
            lblFirstNumber.TabIndex = 14;
            lblFirstNumber.Text = "First Number";
            // 
            // lblSecondNumber
            // 
            lblSecondNumber.AutoSize = true;
            lblSecondNumber.Location = new Point(595, 395);
            lblSecondNumber.Name = "lblSecondNumber";
            lblSecondNumber.Size = new Size(151, 25);
            lblSecondNumber.TabIndex = 15;
            lblSecondNumber.Text = "Secound Number";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(387, 498);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(112, 34);
            btnCalculate.TabIndex = 16;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += button1_Click_1;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(574, 498);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // calculator
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 705);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblSecondNumber);
            Controls.Add(lblFirstNumber);
            Controls.Add(cmbOperation);
            Controls.Add(lblOperation);
            Controls.Add(cmbCategory);
            Controls.Add(lblCatagory);
            Controls.Add(lblResult);
            Controls.Add(textAnswer);
            Controls.Add(secondNumber);
            Controls.Add(firstNumber);
            Name = "calculator";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox firstNumber;
        private TextBox secondNumber;
        private Label lblResult;
        private TextBox textAnswer;
        private Label lblCatagory;
        private ComboBox cmbCategory;
        private Label lblOperation;
        private ComboBox cmbOperation;
        private Label lblFirstNumber;
        private Label lblSecondNumber;
        private Button btnCalculate;
        private Button btnClear;
    }
}
