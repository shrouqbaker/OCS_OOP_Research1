using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCS_OOP_Research1
{
    internal class Student : Person
    {
        public double GPA { get; set; }
        public void studentInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, GPA: {GPA}");
        }
    }
}
