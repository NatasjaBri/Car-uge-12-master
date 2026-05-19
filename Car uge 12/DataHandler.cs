//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Car_uge_12
//{
//        public class DataHandler

//        {

//            public string FilePath { get; set; }


//            public DataHandler(string filePath)

//            {

//                FilePath = filePath;

//            }


//            // Gem alle biler til filen

//            public void SaveCarsToFile(List<Car> cars)

//            {

//                using (StreamWriter sw = new StreamWriter(FilePath))

//                {

//                    foreach (Car car in cars)

//                    {

//                        sw.WriteLine(car.ToString());

//                    }

//                }

//                Console.WriteLine($"{cars.Count} biler gemt i {FilePath}");

//            }


//            // Indlæs alle biler fra filen

//            public List<Car> LoadCarsFromFile()

//            {

//                List<Car> cars = new List<Car>();


//                if (!File.Exists(FilePath))

//                {

//                    Console.WriteLine("Ingen fil fundet — starter med tom liste.");

//                    return cars;

//                }


//                using (StreamReader sr = new StreamReader(FilePath))

//                {

//                    string line;

//                    while ((line = sr.ReadLine()) != null)

//                    {

//                        if (string.IsNullOrEmpty(line)) continue;


//                        string type = line.Split(',')[0];


//                        if (type == "FuelCar")

//                            cars.Add(FuelCar.FromString(line));

//                        else if (type == "ElectricCar")

//                            cars.Add(ElectricCar.FromString(line));

//                    }

//                }


//                Console.WriteLine($"{cars.Count} biler indlaest fra {FilePath}");

//                return cars;

//            }
//        }
//    }
