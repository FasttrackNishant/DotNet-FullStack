using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace Customer_Service_DLL
{
    public class CustomerService
    {
        private readonly ICustomerRepostiory _repository;

        public CustomerService(ICustomerRepostiory customerRepostiory)
        {
            
            _repository = customerRepostiory;
        }

        public int SaveCustomer(Customer customer)
        {
            if(customer==null)
            {
                throw new ArgumentNullException("Customer can not be null");
            }
            if(string.IsNullOrWhiteSpace(customer.Name))
            {
                Console.WriteLine($"empty aaya");
                
                throw new InvalidDataException("Name Cannot be empty");
            }
            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                throw new InvalidDataException("Email cannot be empty");
            }
            if(customer.Id ==0 && _repository.Search(customer.Email)!=null)
            {
                throw new InvalidOperationException("Customer Alerady Exists");
            }
            int custId =0;
            if(customer.Id == 0)
            {
                custId = _repository.Add(customer);
            }
            else    
            {
                custId = _repository.Update(customer);
            }

            if(custId > 10)
            {
                _repository.SendSms();
            }

            return custId;
        }


    }
}