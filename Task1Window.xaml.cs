using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace _16
{
    /// <summary>
    /// Логика взаимодействия для Task1Window.xaml
    /// </summary>
    public partial class Task1Window : Window
    {
        public Task1Window()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(tx1.Text, out double n1) && double.TryParse(tx2.Text, out double n2))
            {
                double result = 0;
                string operation = ((ComboBoxItem)ComboBox.SelectedItem).Content.ToString();
                switch (operation)
                {
                    case "+": result = n1 + n2; break;
                    case "-": result = n1 - n2; break;
                    case "*": result = n1 * n2; break;
                    case "/":
                        if (n2 != 0) result = n1 / n2;
                        else { MessageBox.Show("На ноль делить нельзя!"); return; }
                        break;
                    case "^": result = Math.Pow(n1, n2); break;
                    case "%":
                        if (n2 != 0) result = n1 % n2;
                        else { MessageBox.Show("На ноль делить нельзя!"); return; }
                        break;
                }
                txresult.Text = result.ToString();
            }
            else
            {
                MessageBox.Show("Введите корректные числа!"); return;
            }
        }
    }
}
