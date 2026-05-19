using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using CarApp.Core.Models;

namespace CarApp.Core.Repositories
{
    public class FileCarRepository : ICarRepository
    {
        public string FilePath { get; set; }

        public FileCarRepository(string filePath)
        {
            FilePath = filePath;
            // Sikr at filen eksisterer
            if (!File.Exists(FilePath))
            {
                File.Create(FilePath).Close();
            }
        }

        public IEnumerable<Car> GetAll()
        {
            // Læs alle linjer med StreamReader
            var cars = new List<Car>();

            {
                return File.ReadAllLines(FilePath)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .Select(line =>
                    {
                        var parts = line.Split(',');

                        return parts[0] switch
                        {
                            "FuelCar" => (Car)FuelCar.FromString(line),
                            "ElectricCar" => (Car)ElectricCar.FromString(line),
                            _ => null
                        };
                    })
                    .Where(car => car != null)
                    .Cast<Car>()
                    .ToList();

                // For hver linje: split paa komma, tjek type (parts[0])
                // Kald FuelCar.FromString() eller ElectricCar.FromString()

            }
        }

        public Car GetByLicensePlate(string licensePlate)
        {
            // Brug GetAll() og find bilen med den givne nummerplade
            return GetAll().FirstOrDefault(car => car.LicensePlate == licensePlate);
        }

        public void Add(Car car)
        {
            // Skriv car.ToString() som en ny linje med StreamWriter (append)
            using (var writer = new StreamWriter(FilePath, append: true))
            {
                writer.WriteLine(car.ToString());
            }
        }

        public void Update(Car car)
        {
            // Indlæs alle biler, find og erstat, skriv hele filen igen
            var cars = GetAll().ToList();
            var index = cars.FindIndex(c => c.LicensePlate == car.LicensePlate);
            if (index != -1)
            {
                using (var writer = new StreamWriter(FilePath, append: false))
                {
                    foreach (var c in cars)
                        writer.WriteLine(c.ToString());
                }
            }
        }

        public void Delete(string licensePlate)
        {
            // Indlæs alle, fjern bilen, skriv hele filen igen
            var cars = GetAll().ToList();

            var carToRemove = cars
                .FirstOrDefault(c => c.LicensePlate.Equals(licensePlate, StringComparison.OrdinalIgnoreCase));

            if (carToRemove != null)
            {
                cars.Remove(carToRemove);

                using (var writer = new StreamWriter(FilePath, append: false))
                {
                    foreach (var c in cars)
                        writer.WriteLine(c.ToString());
                }

            }

        }
    }
}
