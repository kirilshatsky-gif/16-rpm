using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _16
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenTask1_Click(object sender, RoutedEventArgs e) { Task1Window window = new Task1Window(); window.Show(); }
        private void OpenTask2_Click(object sender, RoutedEventArgs e) { Task2Window window = new Task2Window(); window.Show(); }
        private void OpenTask3_Click(object sender, RoutedEventArgs e) { Task3Window window = new Task3Window(); window.Show(); }
    }
}