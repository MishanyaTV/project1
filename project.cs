using System;
namespace Name
{
    class HelloWorld
    {
        static void Main()
        {
            System.Console.WriteLine("Число 1: ");
            int num1 = int.Parse(Console.ReadLine());
            System.Console.WriteLine("Число 2: ");
            int num2 = int.Parse(Console.ReadLine());
            string result = num1 > num2 ? "Число 1 больше" : num2 > num1 ? "Число 2 больше" : "Числа равны";
            System.Console.WriteLine(result);
        }
    }
}