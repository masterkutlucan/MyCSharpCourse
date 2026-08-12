using System;

namespace TypesAndVariables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double number4 = 3.14;
            decimal number5 = 19.99m;
            char character = 'A';
            bool isCSharpFun = true;
            int number1 = 95;
            long number2 = 10000000000;
            short number3 = 30000;
            var number6 = 10; // Implicitly typed variable

            Console.WriteLine("character is {0}", character);
            Console.WriteLine("isCSharpFun is {0}", isCSharpFun);
            Console.WriteLine("number1 is {0}", number1);
            Console.WriteLine("number2 is {0}", number2);
            Console.WriteLine("number3 is {0}", number3);
            Console.WriteLine("number4 is {0}", number4);
            Console.WriteLine("number5 is {0}", number5);
            Console.WriteLine("number6 is {0}", number6);
            Console.WriteLine(Days.Friday);
            Console.WriteLine((int)Days.Friday);
            Console.WriteLine((int)Days.Saturday);
            Console.ReadLine();
        }

    }

    enum Days
    {
        Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday
    }
}
