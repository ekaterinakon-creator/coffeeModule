using System;
namespace homework_coffee
{
        abstract class CoffeeDrink //абстрактный класс
        {
            protected string title;
            protected double price;
            protected double calories;
            protected int syrup;
            protected int espresso;
            protected double syrupPrice = 20;
            protected double espressoPrice = 30;
            protected double syrupKcal = 50;
            protected double espressoKcal = 5;
            public CoffeeDrink()
            {
                Console.WriteLine("\n---Абстрактный напиток. Сработал конструктор :)---");
            }
            protected abstract double TotalPrice();// абстрактный метод
            protected abstract double TotalCalories();// абстрактный метод
            protected void PrintInfo()
            {
                Console.WriteLine($"Кофейный напиток: {title}, " +
                    $"\nСтоимость: {TotalPrice()}, " +
                    $"\nКалорийность: {TotalCalories()} ");
            }
        }
        class Latte : CoffeeDrink
        {
            public Latte()//Наследник
            {
                base.title = "Латте";
                base.price = 150;
                base.calories = 120;
                base.syrup = 0;
                base.espresso = 1;
                base.PrintInfo();
            }
            protected override double TotalPrice()//Реализация абстрактного метода
            {
                return price + (syrup * syrupPrice) + (espresso * espressoPrice);
            }
            protected override double TotalCalories()//Реализация абстрактного метода
            {
                return calories + (syrup * syrupKcal) + (espresso * espressoKcal);
            }
        }
        class Americano : CoffeeDrink
        {
            public Americano()//Наследник
            {
                base.title = "Американо";
                base.price = 100;
                base.calories = 10;
                base.syrup = 0;
                base.espresso = 1;
                base.PrintInfo();
            }
            protected override double TotalPrice()//Реализация абстрактного метода
            {
                return price + (syrup * syrupPrice) + (espresso * espressoPrice);
            }
            protected override double TotalCalories()//Реализация абстрактного метода
            {
                return calories + (syrup * syrupKcal) + (espresso * espressoKcal);
            }
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.BackgroundColor = ConsoleColor.DarkMagenta;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Clear();
                Latte lat = new Latte();
                Americano am = new Americano();
                Console.ReadKey();
            }
        }
    }