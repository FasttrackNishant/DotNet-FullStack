using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using MVC_Consume_FlightAPI.Models;
using Newtonsoft.Json;

namespace MVC_Consume_FlightAPI.Controllers
{
    public class FlightController : Controller
    {

        Uri BASE_URL = new Uri("http://localhost:5272/api");
        private readonly HttpClient _client;

        public FlightController()
        {
            _client = new HttpClient();
            _client.BaseAddress = BASE_URL;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Flight> flightList = new List<Flight>();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/flight").Result;
            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                flightList = JsonConvert.DeserializeObject<List<Flight>>(data);
            }
            return View(flightList);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                Flight flight = new Flight();
                HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/flight/" + id).Result;
                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    flight = JsonConvert.DeserializeObject<Flight>(data);
                }
                return View(flight);
            }
            catch (Exception ex)
            {
                TempData["errormsg"] = ex.Message;
                return View();
                throw;
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Flight flight)
        {
            Console.WriteLine($"{flight.Destination}");

            try
            {

                string data = JsonConvert.SerializeObject(flight);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                HttpResponseMessage response = _client.PostAsync(_client.BaseAddress + "/flight", content).Result;
                if (response.IsSuccessStatusCode)
                {
                    TempData["successmsg"] = "Flight Added Successfully";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["errormsg"] = ex.Message;
                return View();
                throw;
            }

            return View();
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            try
            {
                Console.WriteLine($"here");

                Flight flight = new Flight();
                HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/flight/" + id).Result;
                Console.WriteLine($" for the get{response.StatusCode}");
                
                if (response.IsSuccessStatusCode){
                
                    string result = response.Content.ReadAsStringAsync().Result;
                    var data = JsonConvert.DeserializeObject<Flight>(result);

                    if (data != null)
                    {
                        Console.WriteLine($"in get {data.FlightId}");
                        
                        flight = data;
                    }

                }
                return View(flight);


            }
            catch (Exception ex)
            {

                TempData["errormsg"] = ex.Message;
                return View();
                throw;
            }
        }

        [HttpPost]
        public IActionResult Edit(int id, Flight flight)
        {
            Console.WriteLine($"in the post");
            
            string data = JsonConvert.SerializeObject(flight);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            Console.WriteLine($"{content}");
            
            HttpResponseMessage response = _client.PutAsync(_client.BaseAddress + "/flight/Update/" + id, content).Result;
            Console.WriteLine($"{response.StatusCode} {id}");

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"in success");
                
                TempData["successmsg"] = "Flight Updated Successfully";
                return RedirectToAction("Index");

            }
            return View();

        }



    }
}