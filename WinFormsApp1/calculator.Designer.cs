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
            btnAdd_Click = new Button();
            btnSub_Click = new Button();
            btnMul_Click = new Button();
            btnDiv_Click = new Button();
            firstNumber = new TextBox();
            label1 = new Label();
            label2 = new Label();
            secondNumber = new TextBox();
            label3 = new Label();
            textAnswer = new TextBox();
            SuspendLayout();
            // 
            // btnAdd_Click
            // 
            btnAdd_Click.Location = new Point(331, 391);
            btnAdd_Click.Name = "btnAdd_Click";
            btnAdd_Click.Size = new Size(112, 34);
            btnAdd_Click.TabIndex = 0;
            btnAdd_Click.Text = "+";
            btnAdd_Click.UseVisualStyleBackColor = true;
            btnAdd_Click.Click += button1_Click;
            // 
            // btnSub_Click
            // 
            btnSub_Click.Location = new Point(509, 391);
            btnSub_Click.Name = "btnSub_Click";
            btnSub_Click.Size = new Size(112, 34);
            btnSub_Click.TabIndex = 1;
            btnSub_Click.Text = "––";
            btnSub_Click.UseVisualStyleBackColor = true;
            btnSub_Click.Click += btnSub_Click_Click;
            // 
            // btnMul_Click
            // 
            btnMul_Click.Location = new Point(682, 391);
            btnMul_Click.Name = "btnMul_Click";
            btnMul_Click.Size = new Size(112, 34);
            btnMul_Click.TabIndex = 2;
            btnMul_Click.Text = "×";
            btnMul_Click.UseVisualStyleBackColor = true;
            btnMul_Click.Click += btnMul_Click_Click;
            // 
            // btnDiv_Click
            // 
            btnDiv_Click.Location = new Point(843, 391);
            btnDiv_Click.Name = "btnDiv_Click";
            btnDiv_Click.Size = new Size(112, 34);
            btnDiv_Click.TabIndex = 3;
            btnDiv_Click.Text = "÷";
            btnDiv_Click.UseVisualStyleBackColor = true;
            btnDiv_Click.Click += btnDiv_Click_Click;
            // 
            // firstNumber
            // 
            firstNumber.Location = new Point(509, 155);
            firstNumber.Name = "firstNumber";
            firstNumber.Size = new Size(256, 31);
            firstNumber.TabIndex = 4;
            firstNumber.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(395, 158);
            label1.Name = "label1";
            label1.Size = new Size(92, 25);
            label1.TabIndex = 5;
            label1.Text = "Numbre 1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(395, 255);
            label2.Name = "label2";
            label2.Size = new Size(92, 25);
            label2.TabIndex = 7;
            label2.Text = "Number 2";
            label2.Click += label2_Click;
            // 
            // secondNumber
            // 
            secondNumber.Location = new Point(509, 255);
            secondNumber.Name = "secondNumber";
            secondNumber.Size = new Size(256, 31);
            secondNumber.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(428, 491);
            label3.Name = "label3";
            label3.Size = new Size(70, 25);
            label3.TabIndex = 9;
            label3.Text = "Answer";
            // 
            // textAnswer
            // 
            textAnswer.Location = new Point(509, 488);
            textAnswer.Name = "textAnswer";
            textAnswer.Size = new Size(256, 31);
            textAnswer.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 705);
            Controls.Add(label3);
            Controls.Add(textAnswer);
            Controls.Add(label2);
            Controls.Add(secondNumber);
            Controls.Add(label1);
            Controls.Add(firstNumber);
            Controls.Add(btnDiv_Click);
            Controls.Add(btnMul_Click);
            Controls.Add(btnSub_Click);
            Controls.Add(btnAdd_Click);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd_Click;
        private Button btnSub_Click;
        private Button btnMul_Click;
        private Button btnDiv_Click;
        private TextBox firstNumber;
        private Label label1;
        private Label label2;
        private TextBox secondNumber;
        private Label label3;
        private TextBox textAnswer;
    }
}
