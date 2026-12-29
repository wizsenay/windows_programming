namespace WinFormsApp1
{
    public partial class calculator : Form
    {
        public calculator()
        {
            InitializeComponent();

            cmbCategory.Items.Add("Basic Arithmetic");
            cmbCategory.Items.Add("Trigonometry");
            cmbCategory.Items.Add("Powers and Logarithms");
            cmbCategory.Items.Add("Unit converter");


            lblFrom.Visible = false;
            cmbFrom.Visible = false;

            lblTo.Visible = false;
            cmbTo.Visible = false;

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

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void secondNumber_TextChanged(object sender, EventArgs e)
        {

        }



        private void button1_Click_1(object sender, EventArgs e)
        {
            string category = cmbCategory.SelectedItem?.ToString();
            string operation = cmbOperation.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Please select a category!");
                return;
            }

            if (string.IsNullOrEmpty(operation))
            {
                MessageBox.Show("Please select an operation!");
                return;
            }

            if (!double.TryParse(firstNumber.Text, out double num1))
            {
                MessageBox.Show("Please enter a valid first number!");
                return;
            }

            bool needsSecondNumber =
                category == "Basic Arithmetic" ||
                operation == "xʸ" ||
                operation == "ʸ√x";

            double num2 = 0;

            if (needsSecondNumber)
            {
                if (!double.TryParse(secondNumber.Text, out num2))
                {
                    MessageBox.Show("Please enter a valid second number!");
                    return;
                }
            }

            double result = 0;

            try
            {
                if (category == "Basic Arithmetic")
                {
                    result = basicArithmetic(operation, num1, num2);
                }
                else if (category == "Trigonometry")
                {
                    result = trigonometry(operation, num1);
                }
                else if (category == "Powers and Logarithms")
                {
                    result = powersAndLogarithms(operation, num1, num2);
                }
                else if (category == "Unit converter")
                {
                    string fromUnit = cmbFrom.SelectedItem?.ToString();
                    string toUnit = cmbTo.SelectedItem?.ToString();

                    if(operation == "Length")
                        result = convertLength(fromUnit, toUnit, num1);
                    else if(operation == "Mass")
                        result = convertMass(fromUnit, toUnit, num1);
                    else if(operation == "Temperature")
                        result = convertTemperature(fromUnit, toUnit, num1);
                    else if(operation == "Time")
                        result = convertTime(fromUnit, toUnit, num1);
                    
                }

                textAnswer.Text = result.ToString();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public static double basicArithmetic(string operation, double num1, double num2)
        {
            double result = 0;

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;

                case "-":
                    result = num1 - num2;
                    break;

                case "*":
                    result = num1 * num2;
                    break;

                case "/":
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero!");
                        return 0;
                    }

                    result = num1 / num2;
                    break;

                case "%":
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot calculate modulus by zero!");
                        return 0;
                    }

                    result = num1 % num2;
                    break;

                default:
                    MessageBox.Show("This operation is not implemented yet!");
                    break;
            }

            return result;
        }

        private double trigonometry(string operation, double angle)
        {
            // Normalize the angle
            angle %= 360;

            // Handle exact special angles
            if (angle == 90 || angle == -270)
                if (operation == "cos") return 0;

            if (angle == 270 || angle == -90)
                if (operation == "cos") return 0;

            if (angle == 180 || angle == -180)
            {
                if (operation == "sin") return 0;
            }

            if (angle == 0)
            {
                if (operation == "sin") return 0;
            }

            double radians = angle * Math.PI / 180.0;

            switch (operation)
            {
                case "sin":
                    return Math.Sin(radians);

                case "cos":
                    return Math.Cos(radians);

                case "tan":
                    if (Math.Abs(Math.Cos(radians)) < 1e-12)
                        throw new ArgumentException("Tangent is undefined at this angle!");

                    return Math.Tan(radians);

                case "cot":
                    if (Math.Abs(Math.Sin(radians)) < 1e-12)
                        throw new ArgumentException("Cotangent is undefined at this angle!");

                    return Math.Cos(radians) / Math.Sin(radians);

                default:
                    throw new ArgumentException("Unknown trigonometric operation!");
            }
        }


        //public static double trigonometry(string operation, double angle)
        //{
        //    // Convert degrees to radians
        //    double radians = angle * Math.PI / 180.0;

        //    switch (operation)
        //    {
        //        case "sin":
        //            return Math.Sin(radians);

        //        case "cos":
        //            return Math.Cos(radians);

        //        case "tan":
        //            if (Math.Abs(Math.Cos(radians)) < 1e-12)
        //                throw new ArgumentException("Tangent is undefined at this angle!");

        //            return Math.Tan(radians);

        //        case "cot":
        //            if (Math.Abs(Math.Sin(radians)) < 1e-12)
        //                throw new ArgumentException("Cotangent is undefined at this angle!");

        //            return Math.Cos(radians) / Math.Sin(radians);

        //        default:
        //            throw new ArgumentException("Unknown trigonometric operation!");
        //    }
        //}


        public static double powersAndLogarithms(
            string operation, double num1, double num2)
        {
            switch (operation)
            {
                case "xʸ":
                    return Math.Pow(num1, num2);

                case "ʸ√x":

                    if (num2 == 0)
                        throw new ArgumentException("Root degree cannot be zero!");

                    if (num1 == 0 && num2 < 0)
                        throw new ArgumentException("Cannot calculate this root!");

                    // Handle negative numbers with odd integer roots
                    if (num1 < 0)
                    {
                        if (num2 % 2 != 0 && num2 == Math.Truncate(num2))
                            return -Math.Pow(-num1, 1.0 / num2);

                        throw new ArgumentException(
                            "Negative numbers require an odd integer root degree!");
                    }

                    return Math.Pow(num1, 1.0 / num2);

                case "log₁₀":
                    if (num1 <= 0)
                        throw new ArgumentException("Logarithm requires a positive number!");

                    return Math.Log10(num1);

                case "ln":
                    if (num1 <= 0)
                        throw new ArgumentException("Natural logarithm requires a positive number!");

                    return Math.Log(num1);

                default:
                    throw new ArgumentException("Unknown mathematical operation!");
            }
        }

        private double convertLength(string fromUnit, string toUnit, double value)
        {
            double meters = 0;

            switch (fromUnit)
            {
                case "Meter":
                    meters = value;
                    break;

                case "Kilometer":
                    meters = value * 1000;
                    break;

                case "Centimeter":
                    meters = value / 100;
                    break;

                case "Millimeter":
                    meters = value / 1000;
                    break;

                case "Mile":
                    meters = value * 1609.344;
                    break;

                case "Foot":
                    meters = value * 0.3048;
                    break;

                default:
                    throw new ArgumentException("Invalid source length unit!");
            }

            switch (toUnit)
            {
                case "Meter":
                    return meters;

                case "Kilometer":
                    return meters / 1000;

                case "Centimeter":
                    return meters * 100;

                case "Millimeter":
                    return meters * 1000;

                case "Mile":
                    return meters / 1609.344;

                case "Foot":
                    return meters / 0.3048;

                default:
                    throw new ArgumentException("Invalid target length unit!");
            }
        }

        private double convertMass(string fromUnit, string toUnit, double value)
        {
            double kilograms = 0;

            switch (fromUnit)
            {
                case "Kilogram":
                    kilograms = value;
                    break;

                case "Gram":
                    kilograms = value / 1000;
                    break;

                case "Milligram":
                    kilograms = value / 1000000;
                    break;

                case "Pound":
                    kilograms = value * 0.45359237;
                    break;

                default:
                    throw new ArgumentException("Invalid source mass unit!");
            }

            switch (toUnit)
            {
                case "Kilogram":
                    return kilograms;

                case "Gram":
                    return kilograms * 1000;

                case "Milligram":
                    return kilograms * 1000000;

                case "Pound":
                    return kilograms / 0.45359237;

                default:
                    throw new ArgumentException("Invalid target mass unit!");
            }
        }

        private double convertTemperature(string fromUnit, string toUnit, double value)
        {
            double celsius = 0;

            switch (fromUnit)
            {
                case "Celsius":
                    celsius = value;
                    break;

                case "Fahrenheit":
                    celsius = (value - 32) * 5 / 9;
                    break;

                case "Kelvin":
                    celsius = value - 273.15;
                    break;

                default:
                    throw new ArgumentException("Invalid source temperature unit!");
            }

            switch (toUnit)
            {
                case "Celsius":
                    return celsius;

                case "Fahrenheit":
                    return (celsius * 9 / 5) + 32;

                case "Kelvin":
                    return celsius + 273.15;

                default:
                    throw new ArgumentException("Invalid target temperature unit!");
            }
        }

        private double convertTime(string fromUnit, string toUnit, double value)
        {
            double seconds = 0;

            switch (fromUnit)
            {
                case "Second":
                    seconds = value;
                    break;

                case "Minute":
                    seconds = value * 60;
                    break;

                case "Hour":
                    seconds = value * 3600;
                    break;

                case "Day":
                    seconds = value * 86400;
                    break;

                default:
                    throw new ArgumentException("Invalid source time unit!");
            }

            switch (toUnit)
            {
                case "Second":
                    return seconds;

                case "Minute":
                    return seconds / 60;

                case "Hour":
                    return seconds / 3600;

                case "Day":
                    return seconds / 86400;

                default:
                    throw new ArgumentException("Invalid target time unit!");
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbOperation.Items.Clear();
            lblFrom.Visible = false;
            cmbFrom.Visible = false;

            lblTo.Visible = false;
            cmbTo.Visible = false;
            
            if (cmbCategory.SelectedIndex == 0)
            {

                cmbOperation.Items.Add("+");
                cmbOperation.Items.Add("-");
                cmbOperation.Items.Add("*");
                cmbOperation.Items.Add("/");
                cmbOperation.Items.Add("%");
            }
            else if (cmbCategory.SelectedIndex == 1)
            {

                cmbOperation.Items.Add("sin");
                cmbOperation.Items.Add("cos");
                cmbOperation.Items.Add("tan");
                cmbOperation.Items.Add("cot");
            }
            else if (cmbCategory.SelectedIndex == 2)
            {

                cmbOperation.Items.Add("xʸ");
                cmbOperation.Items.Add("ʸ√x");
                cmbOperation.Items.Add("log₁₀");
                cmbOperation.Items.Add("ln");
            }
            else if (cmbCategory.SelectedIndex == 3)
            {               

                lblFrom.Visible = true;
                cmbFrom.Visible = true;

                lblTo.Visible = true;
                cmbTo.Visible = true;

                cmbOperation.Items.Add("Length");
                cmbOperation.Items.Add("Mass");
                cmbOperation.Items.Add("Temperature");
                cmbOperation.Items.Add("Time");                
            }
        }


        private void cmbOperation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOperation.SelectedIndex == -1)
                return;

            firstNumber.Clear();
            secondNumber.Clear();
            textAnswer.Clear();

            string operation = cmbOperation.SelectedItem.ToString();

            bool needsSecondNumber =
                operation == "+" ||
                operation == "-" ||
                operation == "*" ||
                operation == "/" ||
                operation == "%" ||
                operation == "xʸ" ||
                operation == "ʸ√x";

            lblSecondNumber.Visible = needsSecondNumber;
            secondNumber.Visible = needsSecondNumber;

            

            if (operation == "sin" || operation == "cos" ||
                operation == "tan" || operation == "cot")
            {
                lblFirstNumber.Text = "Angle (degrees)";
            }
            else if (operation == "xʸ")
            {
                lblFirstNumber.Text = "Base (x)";
                lblSecondNumber.Text = "Exponent (y)";
            }
            else if (operation == "ʸ√x")
            {
                lblFirstNumber.Text = "Number (x)";
                lblSecondNumber.Text = "Root degree (y)";
            }
            else if (cmbCategory.SelectedIndex == 3)
            {
                lblFirstNumber.Text = "Enter Value";
                loadUnits(cmbOperation.SelectedItem.ToString());
            }
            else
            {
                lblFirstNumber.Text = "Frist Number";
                lblSecondNumber.Text = "Second Number";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            firstNumber.Clear();
            secondNumber.Clear();

            textAnswer.Clear();

            cmbCategory.SelectedIndex = -1;
            cmbOperation.Items.Clear();

            lblFirstNumber.Text = "Number";
            lblSecondNumber.Text = "Second Number";

            secondNumber.Visible = false;
            lblSecondNumber.Visible = false;

            firstNumber.Focus();
        }


        private void loadUnits(string conversionType)
        {
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            if (conversionType == "Length")
            {
                cmbFrom.Items.AddRange(new object[]
                {
            "Meter", "Kilometer", "Centimeter",
            "Millimeter", "Mile", "Foot"
                });
            }
            else if (conversionType == "Mass")
            {
                cmbFrom.Items.AddRange(new object[]
                {
            "Kilogram", "Gram", "Milligram", "Pound"
                });
            }
            else if (conversionType == "Temperature")
            {
                cmbFrom.Items.AddRange(new object[]
                {
            "Celsius", "Fahrenheit", "Kelvin"
                });
            }
            else if (conversionType == "Time")
            {
                cmbFrom.Items.AddRange(new object[]
                {
            "Second", "Minute", "Hour", "Day"
                });
            }

            // Copy the same units into the destination ComboBox
            foreach (var unit in cmbFrom.Items)
            {
                cmbTo.Items.Add(unit);
            }

            cmbFrom.SelectedIndex = -1;
            cmbTo.SelectedIndex = -1;
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
