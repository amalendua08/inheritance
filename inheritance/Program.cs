/*using System;

namespace MyProgram
{
    
   public class Animal
    {
        public string Name;
        public void Eat()
        {
            Console.WriteLine("Eating...");
        }
    }
    public class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Barking...");
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            Dog myDog = new Dog();
            myDog.Name = "Buddy";
            Console.WriteLine(myDog.Name);
            myDog.Eat();
            myDog.Bark();
        }
    }
}
*/

/*using System;

namespace MyProgram
{
    sealed class Animal //running this will give error as sealed class cannot be inherited
    {
        public string Name;
        public void Eat()
        {
            Console.WriteLine("Eating...");
        }
    }
    public class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Barking...");
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            Dog myDog = new Dog();
            myDog.Name = "Buddy";
            Console.WriteLine(myDog.Name);
            myDog.Eat();
            myDog.Bark();
        }
    }
}*/


using System; //multilevel inheritance example

namespace MyProgram
{
    public class Vehicle
    {
        public void Start()
        {
            Console.WriteLine("Vehicle is starting...");
        }
    }
    public class Car : Vehicle
    {
        public void Drive()
        {
            Console.WriteLine("Car is driving...");
        }
    }
    public class ElectricCar : Car
    {
        public void ChargeBattery()
        {
            Console.WriteLine("ElectricCar is charging...");
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            ElectricCar myElectricCar = new ElectricCar();
            myElectricCar.Start();      
            myElectricCar.Drive();        
            myElectricCar.ChargeBattery();
        }
    }
}