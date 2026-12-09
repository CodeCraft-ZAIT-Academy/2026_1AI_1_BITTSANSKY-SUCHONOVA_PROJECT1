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
    /// Interaction logic for bedroom.xaml
    /// </summary>
    public partial class bedroom : Window
    {
        List<House> house = new List<House>();
        public bedroom()
        {
            InitializeComponent();

            house.Add(new House("LightBulb1", "Bedroom", "On", 75, 22, "Warm White"));
            house.Add(new House("Blinds", "Bedroom", "Open", 0, 0, "N/A"));
            house.Add(new House("LightSwitch", "Bedroom", "On", 0, 0, "N/A"));

            lbDevices.ItemsSource = house;
        }

        

        private void PropertiesButton(object sender, RoutedEventArgs e)
        {
            PropertiesWindow window = new PropertiesWindow();
            window.Owner = this;

            bool? vysledok = window.ShowDialog();

            if (vysledok == true)
            {
                lblStatus.Content = window.State;
                lblBrightness.Content = window.Brightness;
                lblTemperature.Content = window.Temperature;
                lblColor.Content = window.Color;
            }
        }

        private void lbDevices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbDevices.SelectedItem != null)
            {
                House h = (House)lbDevices.SelectedItem;

                lblStatus.Content = h.Status;
                lblBrightness.Content = h.Brightness + " %";
                lblTemperature.Content = h.Temperature + " K";
                lblColor.Content = h.Color;
            }
        }
    }
}
