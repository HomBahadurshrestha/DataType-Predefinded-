using System;

namespace DataTypeDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Integer (32-bit)
            int age = 25;

            // Boolean (true/false)
            bool isStudent = true;

            // Long (64-bit integer)
            long worldPopulation = 8000000000;

            // Double (high precision decimal number)
            double piValue = 3.1415926535;

            // Float (single precision decimal number)
            float price = 199.99f; // 'f' is required for float

            // Decimal (used for money, high precision)
            decimal bankBalance = 10500.75m; // 'm' is required for decimal

            // Char (single character)
            char grade = 'A';

            // String (text)
            string fullName = "Ram Shrestha";

            // Displaying values
            Console.WriteLine("----- Data Type Demo -----");
            Console.WriteLine($"Integer (age): {age}");
            Console.WriteLine($"Boolean (isStudent): {isStudent}");
            Console.WriteLine($"Long (worldPopulation): {worldPopulation}");
            Console.WriteLine($"Double (piValue): {piValue}");
            Console.WriteLine($"Float (price): {price}");
            Console.WriteLine($"Decimal (bankBalance): {bankBalance}");
            Console.WriteLine($"Char (grade): {grade}");
            Console.WriteLine($"String (fullName): {fullName}");
        }
    }
}
