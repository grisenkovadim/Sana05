using System;
using System.Collections.Generic;
namespace task1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Toyota", "Camry", 2020, 25000, 4, "Бензин"),
                new Truck("Volvo", "FH16", 2018, 80000, 20, 4),
                new Motorcycle("Yamaha", "R1", 2021, 15000, 1.0, true)
            };

            double totalTax = 0;
            Vehicle fastestVehicle = vehicles[0];
            Console.WriteLine("=== Інформація про транспортні засоби ===\n");
            foreach (Vehicle v in vehicles)
            {
                v.DisplayInfo();
                Console.WriteLine("---------------------------");

                totalTax += v.CalculateTax();

                if (v.GetMaxSpeed() > fastestVehicle.GetMaxSpeed())
                {
                    fastestVehicle = v;
                }
            }
            Console.WriteLine($"Загальна сума транспортного податку: {totalTax}");

            Console.WriteLine("\nТранспортний засіб з найбільшою швидкістю:");
            fastestVehicle.DisplayInfo();
        }
    }
}
