using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _02_Web_MVC_Crud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace _02_Web_MVC_Crud.Controllers
{
    public class StudentController : Controller
    {
        private string url = "http://localhost:5262/api/StudentAPI";
        private HttpClient client = new HttpClient();

        [HttpGet]

        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            HttpResponseMessage response = client.GetAsync(url).Result;
            if(response.IsSuccessStatusCode)
            {
                //json stored in the list
                string result = response.Content.ReadAsStringAsync().Result; 
                var data = JsonConvert.DeserializeObject<List<Student>>(result);
                if(data !=null)
                {
                    students = data;
                }
            }
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student std)
        {
            string data = JsonConvert.SerializeObject(std);
            StringContent content = new StringContent(data,Encoding.UTF8,"application/json");
            HttpResponseMessage response = client.PostAsync(url, content).Result;
            if(response.IsSuccessStatusCode)
            {
                TempData["InsertMessage"] = "Student Added";
                return RedirectToAction("Index");
            }
            return View();

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url+id).Result;
            if(response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);
                if(data != null)
                {
                    std = data;
                }

            }
            return View(std);

        }
        [HttpPost]
        public IActionResult Edit(Student std)
        {
            string data = JsonConvert.SerializeObject(std);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = client.PutAsync(url+std.Id,content).Result;
            if(response.IsSuccessStatusCode)
            {
               //temp data update kardo 

            }
            return View(std);

        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url+id).Result;
            if(response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);
                if(data != null)
                {
                    std = data;
                }

            }
            return View(std);

        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            HttpResponseMessage response = client.DeleteAsync(url+id).Result;
            if(response.IsSuccessStatusCode)
            {
               
                //temp data _> delteed done 

            }
            return View();

        }

      
    }
}