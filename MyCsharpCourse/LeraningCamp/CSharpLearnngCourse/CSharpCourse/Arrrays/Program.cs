using System;

namespace Arrrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] students = { " Fatih", " Ahmet", " Mehmet", " Ayşe", " Zeynep" };

            //foreach (var student in students)
            //{
            //    Console.WriteLine(student);
            //}

            //Console.ReadLine();

            // diziler iki boyutlu olabilir. Örneğişn, bir şehirdeki ilçeleri ve mahalleleri tutmak için iki boyutlu bir dizi kullanılabilir. Örneğin, aşağıdaki kodda 5 şehir ve her şehir için 3 ilçe tutulmaktadır.

            string[,] regions = new string[5, 3]
            {
                {"İstanbul", "Balıkesir", "Yalova"},
                {"Ankara", "Aksaray", "Niğde"},
                {"İzmir", "Aydın", "Manisa"},
                {"Adana", "Muğla", "Antalya"},
                {"Trabzon", "Ordu", "Samsun"}
            };

            for (int i = 0; i < regions.GetLength(0); i++)
            {
                for (int j = 0; j < regions.GetLength(1); j++)
                {
                    Console.Write(regions[i, j] + " ");
                }

                Console.WriteLine();
                Console.WriteLine("***************************");
            }



            Console.ReadLine();
        }
    }
}
