using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BreakFastAPI.Models
{
    public class BreakfastModel
    {
        public Guid Id { get; }
        public string Name { get; }
        public string Description { get; }
        public DateTime StartDateTime { get; }
        public DateTime EndDateTime { get; }
        public DateTime LastModifiedDateTime { get; }
        public List<string> Savory { get; }
        public List<string> Sweet { get; }

        public BreakfastModel(Guid id, string name, string description, DateTime startDateTime, DateTime endDateTime, DateTime lastmodifiedtime, List<string> savory, List<string> sweet)
        {
            Id = id;
            Name = name;
            Description = description;
            StartDateTime = startDateTime;
            EndDateTime = endDateTime;
            LastModifiedDateTime = lastmodifiedtime;
            Savory = savory;
            Sweet = sweet;
        }

    }
}