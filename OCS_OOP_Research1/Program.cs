using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCS_OOP_Research1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1
            Person person1 = new Person();
            Student student1 = new Student();

            person1.Name = "John Doe";
            person1.Age = 25;
            person1.personInfo();

            student1.Name = "Jane Smith";
            student1.Age = 20;
            student1.GPA = 3.8;
            student1.studentInfo();


            //Task 2
            Car car1 = new Car(
                "Toyota",
                2024,
                "Sedan",
                25000.0,
                "Corolla",
                "P12345",
                "White"
                );

            Console.WriteLine(car1.carInfo());
        }
    }
}
