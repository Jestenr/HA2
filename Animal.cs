using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HA2
{
    class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public virtual void MakeSound()
        {
            Console.WriteLine("Животное издает звук");
        }
    }
    class Dog : Animal
    {
        public Dog(string name, int age) : base(name, age) { }
        public override void MakeSound()
        {
            Console.WriteLine($"Собака {Name} лает: Гав-гав!");
        }
    }
    class Cat : Animal
    {
        public Cat(string name, int age) : base(name, age) { }
        public override void MakeSound()
        {
            Console.WriteLine($"Кошка {Name} мяукает: Мяу-мяу!");
        }
    }
    class Programm
    {
        static void main()
        {
            Animal[] animals = new Animal[]
            {
                new Dog("Бобик", 3),
                new Cat("Мурка", 2)
            };
            foreach (var animal in animals)
            {
                animal.MakeSound(); // Полиморфный вызов
            }
        }
    }
}