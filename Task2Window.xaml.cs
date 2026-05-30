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
    /// Логика взаимодействия для Task2Window.xaml
    /// </summary>
    public partial class Task2Window : Window
    {

        private readonly Random _rnd = new();

        public Task2Window()
        {
            InitializeComponent();
        }

        private void Runner_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            double maxX = Math.Max(0, Field.ActualWidth - Runner.Width - 10);
            double maxY = Math.Max(0, Field.ActualHeight - Runner.Height - 10);
            Canvas.SetLeft(Runner, _rnd.NextDouble() * maxX);
            Canvas.SetTop(Runner, _rnd.NextDouble() * maxY);
        }

    }
}
