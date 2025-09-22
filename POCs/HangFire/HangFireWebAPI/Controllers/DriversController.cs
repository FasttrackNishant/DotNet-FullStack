using Hangfire;
using HangFireWebAPI.Models;
using HangFireWebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HangFireWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DriversController : ControllerBase
    {
        private static List<Driver> _drivers = new List<Driver>();

        private readonly ILogger<DriversController> _logger;

        public DriversController(ILogger<DriversController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public IActionResult AddDriver(Driver driver)
        {
            if (ModelState.IsValid)
            {
                _drivers.Add(driver);

                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                RecurringJob.AddOrUpdate<IServiceManagement>(x => x.UpdateDatabase(), Cron.Minutely);
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                BackgroundJob.Enqueue<IServiceManagement>(x => x.SendEmail());
                return CreatedAtAction("GetDriver", new { driver.Id }, driver);
            }
            return BadRequest();
        }

        [HttpGet("{id}")]
        public IActionResult GetDriver(Guid id)
        {
            var driver = _drivers.FirstOrDefault(d => d.Id == id);
            if (driver == null)
            {
                return NotFound();
            }
            return Ok(driver);
        }

        [HttpDelete]
        public IActionResult DeleteDriver(Guid id)
        {
            var driver = _drivers.FirstOrDefault(d => d.Id == id);
            if (driver == null)
            {
                return NotFound();
            }
            _drivers.Remove(driver);
            return NoContent();
        }
    }
}