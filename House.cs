using System;
using System.Collections.Generic;
using System.Text;

namespace HomeHub
{
    public class House
    {
        public string Device { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public double Brightness { get; set; }
        public int Temperature { get; set; }
        public string Color { get; set; }

        public House(string device, string location, string status, double brightness, int temperature, string color)
        {
            Device = device;
            Location = location;
            Status = status;
            Brightness = brightness;
            Temperature = temperature;
            Color = color;
        }
        //ahoj
    }
     
}
