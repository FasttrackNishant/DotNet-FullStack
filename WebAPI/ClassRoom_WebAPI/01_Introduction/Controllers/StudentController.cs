using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _01_Introduction.Models;
using Microsoft.AspNetCore.Mvc;

namespace _01_Introduction.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class StudentController : ControllerBase
    {

        private List<Student> studList;
        public StudentController()
        {
            studList = new List<Student>()
                {
                    new Student(){Id=101,Name="Bill",Marks=34},
                    new Student(){Id=102,Name="xill",Marks=34},
                    new Student(){Id=103,Name="Mill",Marks=34},
                    new Student(){Id=104,Name="Gill",Marks=34}
                };
        }

        [HttpGet]
        public ActionResult Get()
        {
            var data = studList;
            return Ok(data);
        }

        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            var data = studList.FirstOrDefault(x => x.Id == id);
            return Ok(data);
        }

        [HttpPost]
        public ActionResult Post(Student newStudent)
        {
            studList.Add(newStudent);
            return Ok(newStudent);
        }


    }
}