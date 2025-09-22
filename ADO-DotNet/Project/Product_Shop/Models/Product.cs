using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product_Shop.Models
{
    public class Product
    {
        public int id { get; set; }
        public string name { get; set; }
        public decimal price { get; set; }
        public int stock { get; set; }
        public DateTime expirydate { get; set; }

        public override string ToString()
        {
            return $"{name} - {price} - {stock} -{expirydate}";
        }
    }
}