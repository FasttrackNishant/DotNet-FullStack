using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _02_Web_MVC_Crud.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string StudentGender { get; set; }
        public int Age { get; set; }
        public string Standard { get; set; }
        public string FatherName { get; set; }
    }
}

