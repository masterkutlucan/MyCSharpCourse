using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //interfacesler , bir classın birden fazla class tarafından kullanılmasını sağlar, genellikle bir classın birden fazla class tarafından kullanılmasını sağlamak için kullanılır. Interface'ler, bir classın hangi metotları implement etmesi gerektiğini belirten bir sözleşme gibidir.


            // InterfacesINtro();
            //demo();


            ICustomerDal[] customerDals = new ICustomerDal[3]
            {
                new SqlServerCustomerDal(),
                new OracleServerCustomerDal(),
                new MysqlServerCustomerDal()
            };

            foreach (var customerdal in customerDals)
            {
                customerdal.Add();
            }



            Console.ReadLine();
        }

        private static void demo()
        {
            CustomerManager customerManager = new CustomerManager();
            customerManager.Add(new SqlServerCustomerDal());
            customerManager.Add(new OracleServerCustomerDal());
            customerManager.Add(new MysqlServerCustomerDal());
        }

        private static void InterfacesINtro()
        {
            PersonManager manager = new PersonManager();
            manager.Add(new Customer { Id = 1, FirstName = "Fatih", LastName = "Kutlucan", Address = "Ankara" });

            Student student = new Student
            {
                Id = 2,
                FirstName = "Talha",
                LastName = "Kutlucan",
                Department = "Computer Science"
            };
            manager.Add(student); // böylede olur. çünkü student classı IPerson interface'ini implement ediyor.
        }

        interface IPerson
        {
            int Id { get; set; }
            string FirstName { get; set; }
            string LastName { get; set; }

        }



        class Customer : IPerson
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Address { get; set; }


        }


        class Student : IPerson
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Department { get; set; }

        }

        class Worker : IPerson
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Department { get; set; }

        }


        class PersonManager
        {
            public void Add(IPerson person)
            {
                Console.WriteLine(person.FirstName);
            }

        }
    }
}
