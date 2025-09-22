using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;

namespace Customer_Service_DLL
{
    public class CustomerRepository : ICustomerRepostiory
    {
        private readonly IList<Customer> _CustomerList = new List<Customer>();
        public int Add(Customer customer)
        {
            customer.Id = _CustomerList.Max(x=>x.Id)+1;
            _CustomerList.Add(customer);
            return customer.Id;
        }

        public void Delete(int id)
        {
           var customer = Get(id);
           if(customer !=null)
           {
            _CustomerList.Remove(customer);
           }
        }

        public Customer? Get(int id)
        {
            return _CustomerList.FirstOrDefault(x => x.Id == id);
        }

        public Customer? Search(string email)
        {
           return _CustomerList.FirstOrDefault(x=>x.Email == email);
        }

        public void SendSms()
        {
            throw new NotImplementedException();
        }

        public int Update(Customer customer)
        {
            var cust= Get(customer.Id);
            if(cust != null)
            {
                cust.Email = customer.Email;
                cust.Name = customer.Name;
                cust.Address = customer.Address;
            }
            return customer.Id;
        }
    }
}