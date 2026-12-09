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

namespace HomeHub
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

        private void bedroom_click(object sender, RoutedEventArgs e)
        {
            bedroom window = new bedroom();
            window.Owner = this;

            bool? vysledok = window.ShowDialog();

            //if (vysledok == true)
            //{
            //    lblVysledok.Content = window.Meno;
            //}
        }

        private void bathroom_click(object sender, RoutedEventArgs e)
        {

        }

        private void kitchen_click(object sender, RoutedEventArgs e)
        {
            Kitchen window = new Kitchen();
            window.Owner = this;

            bool? vysledok = window.ShowDialog();
        }

        private void entrance_click(object sender, RoutedEventArgs e)
        {

        }
    }
}