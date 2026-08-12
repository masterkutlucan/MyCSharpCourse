using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IterfacesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // SOLID Prensipleri - Interface Segregation Principle (ISP) kısaca, bir sınıfın istemediği veya kullanmadığı metodları içeren bir arayüzü uygulamak zorunda kalmaması gerektiğini belirtir. Bu prensip, arayüzlerin daha küçük ve daha spesifik olmasını teşvik eder, böylece sınıflar yalnızca ihtiyaç duydukları işlevselliği uygular.



            IWorker[] workers = new IWorker[3]
                {
                    new Manager(),
                    new Enginer(),
                    new Robots()
                };

            foreach (var worker in workers)
            {
                worker.Work();

            }

            IEat[] eaters = new IEat[2]
                {
                    new Manager(),
                    new Enginer()
                };

            foreach (var eater in eaters)
            {
                eater.Eat();
            }

            IGetSalary[] salaryReceivers = new IGetSalary[2]
                {
                    new Manager(),
                    new Enginer()
                };

            Console.ReadLine();
        }

        interface IWorker
        {
            void Work();
        }

        interface IEat
        {
            void Eat();
        }

        interface IGetSalary
        {
            void GetSalary();
        }

        class Manager : IWorker, IEat, IGetSalary
        {
            public void Eat()
            {
                Console.WriteLine("Manager is eating");
            }

            public void GetSalary()
            {
                Console.WriteLine("Manager is getting salary");
            }

            public void Work()
            {
                Console.WriteLine("Manager is working");
            }
        }

        class Enginer : IWorker, IEat, IGetSalary
        {
            public void Eat()
            {
                Console.WriteLine("Engineer is eating");
            }

            public void GetSalary()
            {
                Console.WriteLine("Engineer is getting salary");
            }

            public void Work()
            {
                Console.WriteLine("Engineer is working");
            }
        }

        class Robots : IWorker
        {
            public void Work()
            {
                Console.WriteLine("Robots are working");
            }
        }

    }
}
