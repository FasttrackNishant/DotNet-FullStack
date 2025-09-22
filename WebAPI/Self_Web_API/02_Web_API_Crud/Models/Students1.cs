using System;
using System.Collections.Generic;

namespace _02_Web_API_Crud.Models
{
    public partial class Students1
    {
        public int Id { get; set; }
        public string? Studentname { get; set; }
        public string? Studentgender { get; set; }
        public int? Age { get; set; }
        public string? Standard { get; set; }
        public string? Fathername { get; set; }
    }
}
