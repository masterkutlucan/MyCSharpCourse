using System;

namespace Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // formetht();          
            // whilemethot();

            // foreachmethots();


            if (İsPrimeNumber(7))
            {
                Console.WriteLine("This is a Prime number");
            }
            else
            {
                Console.WriteLine("This is not a Prime number");
            }

            Console.ReadLine();
        }

        private static void foreachmethots()
        {
            string[] students = { "Ali", "Veli", "Ayşe", "Fatma" };

            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
        }

        private static void whilemethot()
        {
            int number = 100;
            while (number >= 0)
            {
                Console.WriteLine(number);
                number--;

            }
            Console.WriteLine("Now number is {0}", number);
        }

        private static void formetht()
        {
            for (int i = 0; i <= 100; i++)

            {
                Console.WriteLine(i);

            }
            Console.WriteLine("Döngu bitti.");
        }


        private static bool İsPrimeNumber(int number)
        {
            bool result = true;

            for (int i = 2; i < number-1; i++)
            {
                if (number%i==0)
                {
                    result = false;
                    i = number; // break the loop
                }
            }

            return result;
        }







    }
}
