using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomerManeger customerManeger = new CustomerManeger();

            customerManeger.Add();
            customerManeger.Update();

            ProductManeger productManeger = new ProductManeger();

            productManeger.Add();
            productManeger.Update();

            Customer customer = new Customer();
            customer.Id = 1;
            customer.FirstName = "Fatih";
            customer.LastName ="Kutlucan";
            customer.City = "Ankara";

            Console.WriteLine(customer.Id);
            Console.WriteLine(customer.FirstName);
            Console.WriteLine(customer.LastName);
            Console.WriteLine(customer.City);

            Customer customer2 = new Customer
            {
                Id = 2,
                FirstName = "Talha",
                LastName = "Kutlucan",
                City = "Ankara"
            };//bu şekilde de yazılabilir.


            Console.WriteLine(customer2.Id);
            Console.WriteLine(customer2.FirstName);
            Console.WriteLine(customer2.LastName);
            Console.WriteLine(customer2.City);

            Console.ReadLine();
        }
    }


}
