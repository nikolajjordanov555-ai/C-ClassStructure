using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstClass
{
    internal class FileClass
    {
        //fields
        string name;
        int age;

        //properties
        public string Name { get; set; }
        public int Age { get; set; }

        //constructor
        public FileClass(string name, int age)
        {
            Name = name;
            Age = age;
        }
        //method
        public void print()
        {
            Console.WriteLine("hi");
        }
    }
}
