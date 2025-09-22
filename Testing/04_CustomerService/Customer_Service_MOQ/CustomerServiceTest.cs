using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Customer_Service_DLL;
using Moq;

namespace Customer_Service_MOQ
{
    public class CustomerServiceTest
    {
        private Mock<ICustomerRepostiory> _repository;

        public CustomerServiceTest()
        {
            _repository = new Mock<ICustomerRepostiory>();
        }

        [Fact]
        public void SaveCustomer_ShouldThrowException_WhenNull()
        {
            //arrange
            var service = new CustomerService(_repository.Object);

            //act
            var act = () => { service.SaveCustomer(null); };

            Assert.Throws<ArgumentNullException>(act);
        }
        [Fact]
        public void SaveCustomer_ShouldThrowException_NameEmpty()
        {
            var customer = new Customer { Name = string.Empty }; // test value
            //arrange
            var service = new CustomerService(_repository.Object);
            //objcet ismock object 
            //act
            var act = () => { service.SaveCustomer(customer); };

            var exception = Assert.Throws<InvalidDataException>(act);
            Assert.Equal("Name Cannot be empty", exception?.Message);

        }

        [Fact]
        public void SaveCustomer_ShouldThrowException_WhenEmailEmpty()
        {
            var customer = new Customer { Name = "Sarita", Email = string.Empty }; // test value
            //arrange
            var service = new CustomerService(_repository.Object);
            //objcet ismock object 
            //act
            var act = () => { service.SaveCustomer(customer); };

            var exception = Assert.Throws<InvalidDataException>(act);
            Assert.Equal("Email cannot be empty", exception?.Message);

        }

        [Fact]
        public void SaveCustomer_ShouldThrowException_WhenCustomerExists()
        {
            var customer = new Customer { Id = 0, Name = "Jane Smith", Email = "janesmith@yash.com" }; // test value

            _repository.Setup(x => x.Search(It.IsAny<string>())).Returns(customer);
            //it is method in moq ->


            //arrange
            var service = new CustomerService(_repository.Object);
            //objcet ismock object 
            //act
            var act = () => { service.SaveCustomer(customer); };

            var exception = Assert.Throws<InvalidOperationException>(act);
            Assert.Equal("Customer Alerady Exists", exception?.Message);

        }

        [Fact]
        public void SaveCustomer_ShouldThrowException_WhenValidCustomerAddRequest()
        {
            var customer = new Customer { Id = 0, Name = "Jane Smith", Email = "janesmith@yash.com" }; // test value
            int customerId = 20;
            _repository.Setup(x => x.Search(It.IsAny<string>())).Returns((Customer)null);
            _repository.Setup(x => x.Add(It.IsAny<Customer>())).Returns(customerId);

            //arrange
            var service = new CustomerService(_repository.Object);

            //act
            var custId = service.SaveCustomer(customer); ;

            _repository.Verify(x => x.Add(customer), Times.Once());
            Assert.Equal(custId, customerId);


        }


        [Fact]
        public void SaveCustomer_ShouldUpdateCustomer_WhenValidUpdateRequest()
        {
            // Arrange
            var customer = new Customer { Id = 20, Name = "Sarita", Email = "sarita.Lad@yash.com" };
            _repository.Setup(x => x.Search(It.IsAny<string>())).Returns(customer);
            _repository.Setup(x => x.Update(It.IsAny<Customer>())).Returns(customer.Id);
            var service = new CustomerService(_repository.Object);

            // Act
            var custId = service.SaveCustomer(customer);

            // Assert
            _repository.Verify(x => x.Update(customer), Times.Once());
            Assert.Equal(custId, customer.Id);
        }


        [Fact]
        public void SaveCustomer_ShouldSendSMS_WhenValidInput()
        {
            // Arrange
            var customer = new Customer { Id = 20, Name = "Sarita", Email = "sarita.lad@yash.com" };
            _repository.Setup(x => x.Search(It.IsAny<string>())).Returns(customer);
            _repository.Setup(x => x.Update(It.IsAny<Customer>())).Returns(customer.Id);
            var service = new CustomerService(_repository.Object);

            // Act
            var custId = service.SaveCustomer(customer);

            // Assert
            _repository.Verify(x => x.SendSms(), Times.Once());
        }

        

    }
}