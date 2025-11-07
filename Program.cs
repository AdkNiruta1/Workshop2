using System;
namespace MyConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {

            // Task 1
             string userName = "Niruta";
             int luckyNumber = 2;
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");


            //Task 2
            double radius = 5;
            Console.WriteLine($"Circle Radius: {radius}");
            Console.WriteLine($"Area: {Circle.CalculateArea(5)}");
            Console.WriteLine($"Perimeter: {Circle.CalculatePerimeter(5)}");



            //Task 3
            byte b = 10;
            short s = 200;
            int i = 1000;
            long l = 50000L;
            float f = 3.14f;
            double d = 3.14159;
            decimal dec = 9.99m;
            char c = 'A';
            bool flag = true;

            string strInt = 42.ToString();
            double parsedDouble = double.Parse("3.14");

            Console.WriteLine($"byte: {b}");
            Console.WriteLine($"short: {s}");
            Console.WriteLine($"int: {i}");
            Console.WriteLine($"long: {l}");
            Console.WriteLine($"float: {f}");
            Console.WriteLine($"double: {d}");
            Console.WriteLine($"decimal: {dec}");
            Console.WriteLine($"char:{c}");
            Console.WriteLine($"bool: {flag}");
            Console.WriteLine($"Converted int to string: {strInt}");
            Console.WriteLine($"Converted string to double: {parsedDouble}\n");

            //Task 4

            int[] favNumbers = { 5, 9, 2, 7, 3 };

            Array.Sort(favNumbers);
            Console.WriteLine("Sorted Array:");
            foreach (int num in favNumbers)
                Console.Write(num + "");

            Console.WriteLine("\nReversed Array:");
            Array.Reverse(favNumbers);
            foreach (int num in favNumbers)
                Console.Write(num + "");

            int position = Array.IndexOf(favNumbers, 7);
            Console.WriteLine($"\nPosition of 7: {position}\n");



            // Task 5
            DateTime birthDate = new DateTime(2002, 4, 11); 
            DateTime currentDate = DateTime.Now;
            TimeSpan ageSpan = currentDate - birthDate;
            int ageYears = (int)(ageSpan.Days / 365.25);


            Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
            Console.WriteLine($"Current Date: {currentDate}");
            Console.WriteLine($"Age: {ageYears} years");

            DateTime newDate = birthDate.AddDays(10);
            Console.WriteLine($"Date after adding 10 days: {newDate.ToShortDateString()}\n");


            //Task 6

            List<String> fruits = new List<String>() { "Mango", "Apple", "Banana" };
            fruits.Add("Orange");
            fruits.Remove("Apple");

            Console.WriteLine("Fruits List:");
            foreach (string fruit in fruits)
                Console.WriteLine(fruit);

            Dictionary<int, string> fruitDict = new Dictionary<int, string>()
            {
                {1, "Mango"},
                {2, "Banana"},
                {3, "Orange"}


            };
            fruitDict.Add(4, "Grapes");
            Console.WriteLine("\nFruit Dictionary:");
            foreach (var kvp in fruitDict)
                Console.WriteLine($"key: {kvp.Key}, Value: {kvp.Value}");
        }
    }
}




       

             


