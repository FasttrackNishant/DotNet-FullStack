using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ErrorOr;

namespace BreakFastAPI.ServiceErrors
{
    public static class Errors
    {
        public static class BreakFast
        {
            public static Error NotFound => Error.NotFound(
                code : "BreakFast Not Found",
                description:"BreakFast not found"
            );
        }
    }
}