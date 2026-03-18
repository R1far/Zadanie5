using System;
using System.Windows.Forms;


namespace Zadanie5
{
    public class Car
    {
        public string brand = "Unknown";
        public string model = "Unknown";
        public int year = 2000;

        public Car()
        {
        }

        public string GetInfo()
        {
            return $"Марка: {brand}, Модель: {model}, Год выпуска: {year}";
        }

        public static void CreateCars(Label label)
        {
            Car car1 = new Car { brand = "Toyota", model = "Camry", year = 2020 };
            Car car2 = new Car { brand = "BMW", model = "X5", year = 2022 };
            Car car3 = new Car { brand = "Lada", model = "Vesta" };

            label.Text += car1.GetInfo() + "\n";
            label.Text += car2.GetInfo() + "\n";
            label.Text += car3.GetInfo() + "\n";

        }
    }
}