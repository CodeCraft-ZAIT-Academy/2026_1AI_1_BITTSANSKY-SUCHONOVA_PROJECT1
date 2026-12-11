using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HomeHub
{
    /// <summary>
    /// Interaction logic for Kitchen.xaml
    /// </summary>
    public partial class Kitchen : Window
    {
        List<House> house = new List<House>();
        public Kitchen()
        {
            InitializeComponent();

            house.Add(new House("Kettle", "Kitchen", "Off", 0, 100, "Red"));
            //house.Add(new House("Blinds", "Kitchen", "Closed", "N/A", "N/A", "N/A"));

            lbDevices.ItemsSource = house;
        }
        private void properties(object sender, RoutedEventArgs e)
        {
            PropertiesWindow window = new PropertiesWindow();
            window.Owner = this;

            bool? vysledok = window.ShowDialog();

            if (vysledok == true)
            {
                lblStatus.Content = window.State;
                lblTemperature.Content = window.Temperature;
                lblBrightness.Content = window.Brightness;
                lblColor.Content = window.Color;
            }
        }

        private void lbDevices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbDevices.SelectedItem != null)
            {
                House h = (House)lbDevices.SelectedItem;

                lblStatus.Content = h.Status;
                lblTemperature.Content = h.Temperature + " °C";
                lblBrightness.Content = h.Brightness + " %";
                lblColor.Content = h.Color;
            }
        }

        private void Kettle_Click(object sender, RoutedEventArgs e)
        {
            PropertiesWindow window = new PropertiesWindow();
            window.Owner = this;

            bool? vysledok = window.ShowDialog();

            if (vysledok == true)
            {
                lblStatus.Content = window.State;
                lblTemperature.Content = window.Temperature;
                lblBrightness.Content = window.Brightness;
                lblColor.Content = window.Color;
            }
        }
    }
}
