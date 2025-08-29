using System.Windows;

namespace WPF_SimpleCalculator
{
    public partial class MainWindow : Window
    {
        double firstNumber = 0;
        double secondNumber = 0;
        string operation = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnNumber_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as System.Windows.Controls.Button;
            if (txtDisplay.Text == "0")
                txtDisplay.Text = btn.Content.ToString();
            else
                txtDisplay.Text += btn.Content.ToString();
        }

        private void btnOperator_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as System.Windows.Controls.Button;
            firstNumber = double.Parse(txtDisplay.Text);
            operation = btn.Content.ToString();
            txtDisplay.Text = "0";
        }

        private void btnEquals_Click(object sender, RoutedEventArgs e)
        {
            secondNumber = double.Parse(txtDisplay.Text);
            double result = 0;

            switch (operation)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "-": result = firstNumber - secondNumber; break;
                case "*": result = firstNumber * secondNumber; break;
                case "/": result = secondNumber != 0 ? firstNumber / secondNumber : 0; break;
            }

            txtDisplay.Text = result.ToString();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            secondNumber = 0;
            operation = "";
        }
    }
}