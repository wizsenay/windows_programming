namespace WinFormsApp1
{
    public partial class calculator : Form
    {
        public calculator()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(firstNumber.Text);
            double num2 = double.Parse(secondNumber.Text);

            double result = num1 + num2;

            textAnswer.Text = result.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSub_Click_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(firstNumber.Text);
            double num2 = double.Parse(secondNumber.Text);

            double result = num1 - num2;

            textAnswer.Text = result.ToString();
        }

        private void btnMul_Click_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(firstNumber.Text);
            double num2 = double.Parse(secondNumber.Text);

            double result = num1 * num2;

            textAnswer.Text = result.ToString();
        }

        private void btnDiv_Click_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(firstNumber.Text);
            double num2 = double.Parse(secondNumber.Text);

            double result = num1 / num2;

            textAnswer.Text = result.ToString();
        }
    }
}
