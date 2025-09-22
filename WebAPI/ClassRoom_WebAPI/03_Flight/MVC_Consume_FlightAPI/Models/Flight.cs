using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVC_Consume_FlightAPI.Models
{
      public class Flight
    {
        public int  FlightId { get; set; }

        public string  Start { get; set; }

        public string  Destination { get; set; }

        public DateTime  Start_Time { get; set; }

        public DateTime  Destination_Time { get; set; }
    }
}