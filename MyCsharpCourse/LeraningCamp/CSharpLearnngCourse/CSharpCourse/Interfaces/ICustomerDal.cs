using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal interface ICustomerDal
    {
        void Add();
        void Update();
        void Delete();
    }

    class SqlServerCustomerDal : ICustomerDal
    {
        public void Add()
        {
            Console.WriteLine("Sql Server Added");
        }
        public void Update()
        {
            Console.WriteLine("Sql Server Updated");
        }
        public void Delete()
        {
            Console.WriteLine("Sql Server Deleted");
        }
    }

    class OracleServerCustomerDal : ICustomerDal
    {
        public void Add()
        {
            Console.WriteLine("Oracle Server Added");
        }
        public void Update()
        {
            Console.WriteLine("Oracle Server Updated");
        }
        public void Delete()
        {
            Console.WriteLine("Oracle Server Deleted");
        }
    }

    class MysqlServerCustomerDal : ICustomerDal
    {
        public void Add()
        {
            Console.WriteLine("Mysql Server Added");
        }
        public void Update()
        {
            Console.WriteLine("Mysql Server Updated");
        }
        public void Delete()
        {
            Console.WriteLine("Mysql Server Deleted");
        }
    }


    class CustomerManager
    {
        public void Add(ICustomerDal customerDal)
        {
            customerDal.Add();
        }
    }



}
