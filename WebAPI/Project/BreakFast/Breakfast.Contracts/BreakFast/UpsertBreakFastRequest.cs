using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Breakfast.Contracts.BreakFast
{
    public record UpsertBreakFastRequest
    (   
        Guid Id , 
        string Name,
        string Description,
        DateTime StartDateTime,
        DateTime EndDateTime,
        DateTime LastModifiedTime,
        List<string> Savory,
        List<string> Sweet
        );
}