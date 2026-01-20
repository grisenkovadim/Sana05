using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    public class Motorcycle : Vehicle
    {
        public double EngineVolume;
        public bool HasWindshield;
public Motorcycle(string brand, string model, int year, double price, double enginevolume,bool haswindshield) : base(brand,model,year,price) { 
       
            EngineVolume = enginevolume;
            HasWindshield = haswindshield;
        }
public  override void DisplayInfo()
        {
            Console.WriteLine($"Мотоцикл:{Brand} {Model} {Year}\nЦіна:{Price}\n Обєм двигнуа: {EngineVolume}\nМаксимальна швидкість:{GetMaxSpeed()}\nТранспортний податок:{CalculateTax()}");
        }
        public override double CalculateTax()
        {
            return Price * 0.008 + EngineVolume * 0.5;
        }
        public override double GetMaxSpeed()
        {
            return 200;
        }
    }
}
 