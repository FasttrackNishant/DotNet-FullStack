using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customer_Service_DLL
{
    public interface ICustomerRepostiory
    {
        int Add(Customer customer);
        int Update(Customer customer);

        void Delete (int id);

        Customer ? Get(int id);

        Customer ? Search (string email);

        void SendSms();
    }
}