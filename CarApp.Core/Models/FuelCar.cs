using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

namespace CarApp.Core.Models
{
    public class FuelCar : Car

    {

        public double TankCapacity { get; set; }

        public double FuelLevel { get; set; }

        public double KmPerLiter { get; set; }

        public double Price { get; set; }


        public FuelCar(string brand, string model, int year, string licensePlate, double tankCapacity, double kmPerLiter, double price): base(brand, model, year, licensePlate)

        {

            TankCapacity = tankCapacity;

            FuelLevel = tankCapacity;

            KmPerLiter = kmPerLiter;

            Price = price;

        }


        public override void UpdateEnergyLevel(double km)

        => FuelLevel -= km / KmPerLiter;


        public override string ToString()

        => $"FuelCar,{Brand},{Model},{Year},{LicensePlate}" +

        $",{TankCapacity},{KmPerLiter},{Price}";


        public static FuelCar FromString(string data)

        {

            string[] p = data.Split(',');

            return new FuelCar(p[1], p[2], int.Parse(p[3]), p[4],

            double.Parse(p[5]), double.Parse(p[6]),

            double.Parse(p[7]));

        }

    }
}

