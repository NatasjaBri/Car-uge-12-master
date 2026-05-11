using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

namespace Car_uge_12
{
    public interface ICarRepository
    {
        IEnumerable<Car> GetAll();
        Car? GetByLicensePlate(string licensePlate);
        void Add(Car car);
        void Update(Car car);
        void Delete(string licensePlate);

    }
}
