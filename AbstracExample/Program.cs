using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstracExample
{
    //virtual keyword is used to modify a method, property, indexer, or event
    //declaration and allow for it to be overridden in a derived class.
    //example of virtual method
    public abstract class Animal
    {
        public abstract void MakeSound(); // Abstract method
                                          // (must be implemented in derived classes)
        public virtual void Sleep() // Virtual method (can be overridden in derived classes)
        {
            Console.WriteLine("The animal is sleeping.");
        }
    }
    class Dog : Animal
    {
        public override void MakeSound() // Implementing the abstract method
        {
            Console.WriteLine("Woof!");
        }
        public override void Sleep() // Overriding the virtual method
        {
            Console.WriteLine("The dog is sleeping.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal myDog = new Dog();
            myDog.MakeSound();
            myDog.Sleep();
        }
    }
}
