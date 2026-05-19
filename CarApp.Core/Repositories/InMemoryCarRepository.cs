using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using CarApp.Core.Models;

namespace CarApp.Core.Repositories
{
    public class InMemoryCarRepository : ICarRepository
    {
        private readonly List<Car> _cars = new List<Car>();

        public IEnumerable<Car> GetAll()
        {
            // Returner alle biler i listen
            return _cars;
        }

        public Car GetByLicensePlate(string licensePlate)
        {
            // Find bilen med den givne nummerplade
          foreach (var car in _cars)
            {
                if (car.LicensePlate == licensePlate)
                {
                    return car;
                }
            }
            // Returner null hvis den ikke findes
            return null;
        }

        public void Add(Car car)
        {
            // Tilfoej bilen til listen
            _cars.Add(car);
        }

        public void Update(Car car)
        {
            // Find bilen med samme LicensePlate
                var existingCar = GetByLicensePlate(car.LicensePlate);
            // Erstat den med den opdaterede bil
            if (existingCar != null)
            {
                int index = _cars.IndexOf(existingCar);
                _cars[index] = car;
            }
        }

        public void Delete(string licensePlate)
        {
            // Fjern bilen med den givne nummerplade fra listen
            var car = GetByLicensePlate(licensePlate);
            if (car != null)
            {
                _cars.Remove(car);
            }
        }

    }
}
