using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    public class Car : Vehicle
    {
        public int NumberOfDoors;
        public string FuelType;
        public Car(string brand, string model, int year, double price, int numberOfdoors , string fueltype) : base(brand, model, year, price)
        {
            if (fueltype != "Бензин" && fueltype != "Дизель" && fueltype != "Електро")
                throw new Exception("Помилка типу палива");
            NumberOfDoors = numberOfdoors;
            FuelType = fueltype;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Легковий автомобіль:{Brand} {Model} {Year}\nЦіна:{Price}\nКількість дверей:{NumberOfDoors}\nТип палива:{FuelType}\nМакс.Швид.:{GetMaxSpeed()}\nТранспортний податок:{CalculateTax()}");
        }
        public override double CalculateTax()
        {
            if (FuelType == "Електро")
                return Price * 0.005;
            else
                return Price * 0.015;
        }
        public override double GetMaxSpeed()
        {
            return 180;
        }

    }
}
