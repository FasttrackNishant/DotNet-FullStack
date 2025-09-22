using DemoLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoLibrary.DataAccess
{
    public class DemoDataAccess : IDataAccess
    {
        private List<PersonModel> _persons = new();

        public DemoDataAccess()
        {
            _persons.Add(new PersonModel { Id = 1, FirstName = "Tim", LastName = "Corey" });
            _persons.Add(new PersonModel { Id = 2, FirstName = "Sue", LastName = "Storm" });
            _persons.Add(new PersonModel { Id = 3, FirstName = "Bilbo", LastName = "Baggins" });
            _persons.Add(new PersonModel { Id = 4, FirstName = "Samwise", LastName = "Gamgee" });
        }

        public List<PersonModel> GetPeople()
        {
            return _persons;
        }

        public PersonModel InsertPerson(string firstName, string lastName)
        {
            PersonModel p = new PersonModel { FirstName = firstName, LastName = lastName };
            p.Id = _persons.Max(x => x.Id) + 1;
            _persons.Add(p);
            return p;
        }
    }
}
