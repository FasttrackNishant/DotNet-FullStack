using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _02_Web_API_Crud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _02_Web_API_Crud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentAPIController : ControllerBase
    {
        private readonly DBSet_StudentsContext context;

        public StudentAPIController(DBSet_StudentsContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Students1>>> GetStudents()
        {
            var data = await context.Students1s.ToListAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Students1>> GetStudentById(int id)
        {
            var student = await context.Students1s.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return student;
        }


        [HttpPost]
        public async Task<ActionResult<Students1>> CreateStudent(Students1 std)
        {
            await context.Students1s.AddAsync(std);
            await context.SaveChangesAsync();

            return Ok(std);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Students1>> UpateStudentById(int id, Students1 std)
        {
            if (id != std.Id)
            {
                return BadRequest();
            }
            context.Entry(std).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(std);
        }
    }
}