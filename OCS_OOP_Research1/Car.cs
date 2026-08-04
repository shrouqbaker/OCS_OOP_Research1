using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCS_OOP_Research1
{
    internal class Car
    {
        public string make;
        public int year;
        public string type;
        public double price;

        public string model;
        public string palletNo;
        public string color;

        public Car(string make, int year, string type, double price, string model, string palletNo, string color)
        {
            this.make = make;
            this.year = year;
            this.type = type;
            this.price = price;
            this.model = model;
            this.palletNo = palletNo;
            this.color = color;
        }

        public void start()
        {
            Console.WriteLine("Car is starting...");
        }
        public void stop()
        {
            Console.WriteLine("Car is stopping...");
        }
        public string carInfo()
        {
            return ($"Make: {make}, Model: {model}, Year: {year}.\nType: {type}, Price: {price}, Color:{color} .\nPattet No: {palletNo}");
        }
    }
}
