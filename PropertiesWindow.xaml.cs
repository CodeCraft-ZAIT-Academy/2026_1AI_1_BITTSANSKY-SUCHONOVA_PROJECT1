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
    /// Interaction logic for PropertiesWindow.xaml
    /// </summary>
    public partial class PropertiesWindow : Window
    {
        public string State { get; set; }
        public string Brightness { get; set; }
        public string Temperature { get; set; }
        public string Color { get; set; }

        //List<House> house = new List<House>();
        public PropertiesWindow()
        {
            InitializeComponent();
        }

        private void OnButton(object sender, RoutedEventArgs e)
        {
            State = (string)(lblStatus.Content = "On");
        }

        private void OffButton(object sender, RoutedEventArgs e)
        {
            State = (string)(lblStatus.Content = "Off");
        }

        private void ApplyButton(object sender, RoutedEventArgs e)
        {
            Brightness = (string)(txtbrightness.Text + " %");
            Temperature = (string)(txttemperature.Text);
            Color = (string)((ComboBoxItem)cmbColor.SelectedItem).Content;
            DialogResult = true;
        }




        //private void lbbedroom_selectionchanged(object sender, selectionchangedeventargs e)
        //{
        //    if (lbbedroom.selecteditem != null)
        //    {
        //        house z = (house)lbbedroom.selecteditem;

        //        lblstatus.content = z.status;
        //        lblbrightness.content = z.brightness;
        //    }
        //}
    }

}
