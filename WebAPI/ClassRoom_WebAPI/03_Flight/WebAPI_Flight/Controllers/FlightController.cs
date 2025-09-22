using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Flight.Models;

[ApiController]
    [Route("api/[controller]")]
    public class FlightController : ControllerBase
    {
        private readonly AppDbContext _context;
       
        public FlightController(AppDbContext context)
       
        {
            _context = context;
        }
 
        //Get : api/GetFlights
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Flight>>> Getflights()
       
        {
            return await _context.Flights.ToListAsync();
        }
 
        //Get : api/GetFlight/2
        [HttpGet("{id}")]
        public async Task<ActionResult<Flight>> GetFlight(int id)
       
        {
            var flight = await _context.Flights.FindAsync(id);
            if(flight == null)
           
            {
                return NotFound();
            }
            else
           
            {
                return flight;
            }
           
        }
       
        // POSt : api/Flight
        [HttpPost]
       
        public async Task<ActionResult<Flight>> PostFlight(Flight flight)
       
        {
            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();
           
            return CreatedAtAction("GetFlight",new {id = flight.FlightId},flight);
        }
       
        //DELETE : api/Flights/5
        [HttpDelete("{id}")]
        public async Task<IActionResult>DeleteFlight(int id)
       
        {
            var flight = await _context.Flights.FirstOrDefaultAsync(f => f.FlightId == id);
            if(flight == null)
           
            {
                return NotFound();
            }
            else
           
            {
                _context.Flights.Remove(flight);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }
 
        [HttpPut]
        [Route("Update/{id}")]
        public async Task<IActionResult> Put(int id, Flight flight)
 
        {
            Console.WriteLine($"{id} {flight.FlightId}");
            
            if (id != flight.FlightId)
 
            {
                return BadRequest();
            }
            else
 
            {
                _context.Entry(flight).State = EntityState.Modified;
                try
               
                {
                    await _context.SaveChangesAsync();
                }
                catch(DbUpdateConcurrencyException)
               
                {
                        if(!FlightExists(id))
                       
                        {
                            return NotFound();
                        }
                        else
                       
                        {
                            throw;
                        }
                }
            return NoContent();
            }
        }
       
        private bool FlightExists(int id)
       
        {
            return _context.Flights.Any(e => e.FlightId == id);
        }
 
    }