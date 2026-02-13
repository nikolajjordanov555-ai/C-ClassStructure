using System.Net.Cache;

namespace MyFirstClass
{
    public class MyClass
    {
        //fields
        string name;
        int age;

        //properties
        public string Name { get; set; }
        public int Age { get; set; }

        //constructor
        public MyClass(string name, int age)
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
    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
    }
}
