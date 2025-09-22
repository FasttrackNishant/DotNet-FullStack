using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _05_Object_Scope.Service;
using Microsoft.AspNetCore.Mvc;

namespace _05_Object_Scope.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FoodController : ControllerBase
    {
        private readonly iFoodService iFoodService;
        public FoodController(iFoodService foodService)
        {
            iFoodService = foodService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var dish = iFoodService.GetDish();
            return Ok($"Dish Served is {dish}");
        }
    }
}