using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BukerBreakfast.Models
{
    public class Breakfast
    {
        public Guid Id { get; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public DateTime LastModifiedDateTime { get; set; }
        public List<string> Savory { get; set; }
        public List<string> Sweet { get; set; }


        public Breakfast(Guid id, string name, string description, DateTime startDateTime, DateTime endDateTime, DateTime lastmodifiedtime, List<string> savory, List<string> sweet)
        {
            Id = id;
            Name = name;
            Description = description;
            StartDateTime = startDateTime;
            EndDateTime = endDateTime;
            LastModifiedDateTime = lastmodifiedtime;
            Savory =savory ;
            Sweet = sweet;
        }

    }
}