using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _01_Introduction.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FruitsAPIController : ControllerBase
    {
        public List<string> fruits = new List<string>()
        {
            "Apple",
            "Mango",
            "Cherry",
            "Grapes"
        };

        [HttpGet]
        public List<string> GetFruits()
        {
            return fruits;
        }

        [HttpGet("{id}")]
        public string GetFruitsById(int id)
        {
            return fruits.ElementAt(id);
        }

    }
}

/*

api/fruitscontroller

*/