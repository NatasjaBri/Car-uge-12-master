using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

namespace CarApp.Core.Models
{
    public class ElectricCar : Car // IInsurable, ISellable
    {
        public double BatteryCapacity { get; set; }

        public double BatteryLevel { get; set; }

        public double KmPerKwh { get; set; }

        public double Price { get; set; }


        public ElectricCar(string brand, string model, int year, string licensePlate, double batteryCapacity, double kmPerKwh, double price) : base(brand, model, year, licensePlate)

        {

            BatteryCapacity = batteryCapacity;

            BatteryLevel = batteryCapacity;

            KmPerKwh = kmPerKwh;

            Price = price;

        }


        public override void UpdateEnergyLevel(double km)

        => BatteryLevel -= km / KmPerKwh;


        public override string ToString()

        => $"ElectricCar,{Brand},{Model},{Year},{LicensePlate}" +

        $",{BatteryCapacity},{KmPerKwh},{Price}";


        public static ElectricCar FromString(string data)

        {

            string[] p = data.Split(',');

            return new ElectricCar(p[1], p[2], int.Parse(p[3]), p[4],

            double.Parse(p[5]), double.Parse(p[6]),

            double.Parse(p[7]));

        }
    }

}
