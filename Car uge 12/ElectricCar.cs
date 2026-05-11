using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

namespace Car_uge_12
{
    public class ElectricCar : Car, IInsurable, ISellable
    {
        public double BatteryCapacity { get; private set; }
        public double BatteryLevel { get; private set; }
        public double KmPerKwh { get; private set; }

        public string RegistrationNumber => LicensePlate;
        public double Price { get; set; }

        public ElectricCar(string brand, string model, int year,
                           double batteryCapacity, double kmPerKwh, string licensePlate) : base(brand, model, year, licensePlate)
        {
            BatteryCapacity = batteryCapacity;
            KmPerKwh = kmPerKwh;
            BatteryLevel = batteryCapacity;
            
        }
        public double GetInsuranceRate()
        { return 1.2; }
        public string GetSalesSummary()
        {
            return $"Salg af {Brand} {Model} ({Year}) - Pris: {Price} kr. | Batterikapacitet: {BatteryCapacity} kWh | Rækkevidde: {BatteryCapacity * KmPerKwh} km";
        }
        public override void UpdateEnergyLevel(double km)
        {
            BatteryLevel -= km / KmPerKwh;
            if (BatteryLevel < 0) BatteryLevel = 0;
        }

        public void Charge(double kwh)
        {
            BatteryLevel = Math.Min(BatteryLevel + kwh, BatteryCapacity);
        }
     
// ElectricCar.cs — tilføj denne override

        public override string ToString()

        {

            return

            $"ElectricCar,{Brand},{Model},{Year},{LicensePlate},{BatteryCapacity},{KmPerKwh}";

        }

        // ElectricCar.cs — tilføj denne statiske metode

        public static ElectricCar FromString(string data)

        {

            string[] parts = data.Split(',');

            return new ElectricCar(

            brand: parts[1],

            model: parts[2],

            year: int.Parse(parts[3]),

            batteryCapacity: double.Parse(parts[4]),

            kmPerKwh: double.Parse(parts[5]),

            licensePlate: parts[6]

            );

        }
    }

}
