using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    public class Truck : Vehicle
    {
        public double LoadCapacity;
        public int NumberOfAxles;
        public Truck(string brand, string model, int year, double price, double loadcapacity, int numberofaxles) : base(brand, model, year, price)
        {
            LoadCapacity = loadcapacity;
            NumberOfAxles = numberofaxles;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Вантажівка:{Brand} {Model} {Year}\nЦіна:{Price}\nВантажопідйомність:{LoadCapacity}\nКількість осей:{NumberOfAxles}\nМаксимальна швидкість: {GetMaxSpeed()}\nТранспортний податок:{CalculateTax()}");
        }
        public override double CalculateTax()
        {
            return Price * 0.02 + LoadCapacity * 1000;
        }
        public override double GetMaxSpeed()
        {
            return 120;
        }

    } 
}
