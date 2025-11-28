using System;
using System.Windows;
using System.Windows.Controls;
using System.Globalization;
using Lab2_Yarmingin.D.I_.Formulas;

namespace Lab2_Yarmingin.D.I_
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double result = 0;

                if (RadioFormula1.IsChecked == true)
                {
                    var formula = new Formula1
                    {
                        A = ConvertToDouble(TextA1.Text),
                        F = Convert.ToDouble(((ComboBoxItem)ComboF1.SelectedItem).Content)
                    };
                    result = formula.Calculate();
                }
                else if (RadioFormula2.IsChecked == true)
                {
                    var formula = new Formula2
                    {
                        A = ConvertToDouble(TextA2.Text),
                        B = ConvertToDouble(TextB2.Text),
                        F = Convert.ToDouble(((ComboBoxItem)ComboF2.SelectedItem).Content)
                    };
                    result = formula.Calculate();
                }
                else if (RadioFormula3.IsChecked == true)
                {
                    var formula = new Formula3
                    {
                        A = ConvertToDouble(TextA3.Text),
                        B = ConvertToDouble(TextB3.Text),
                        C = Convert.ToDouble(((ComboBoxItem)ComboC3.SelectedItem).Content),
                        D = Convert.ToDouble(((ComboBoxItem)ComboD3.SelectedItem).Content)
                    };
                    result = formula.Calculate();
                }
                else if (RadioFormula4.IsChecked == true)
                {
                    var formula = new Formula4
                    {
                        C = Convert.ToDouble(((ComboBoxItem)ComboC4.SelectedItem).Content),
                        D = ConvertToDouble(TextD4.Text),
                        A = ConvertToDouble(TextA4.Text)
                    };
                    result = formula.Calculate();
                }
                else if (RadioFormula5.IsChecked == true)
                {
                    var formula = new Formula5
                    {
                        A = ConvertToDouble(TextA5.Text),
                        F = ConvertToDouble(TextF5.Text),
                        X = ConvertToDouble(TextX5.Text),
                        Y = ConvertToDouble(TextY5.Text),
                        N = Convert.ToInt32(((ComboBoxItem)ComboN5.SelectedItem).Content),
                        K = Convert.ToInt32(((ComboBoxItem)ComboK5.SelectedItem).Content)
                    };
                    result = formula.Calculate();
                }

                MessageBox.Show($"Результат: {result:F4}", "Расчет завершен",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private double ConvertToDouble(string text)
        {
            return Convert.ToDouble(text.Replace(",", "."), CultureInfo.InvariantCulture);
        }
    }
}