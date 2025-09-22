using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BreakFastAPI.Controllers
{
    public class ErrorsController : ControllerBase
    {
        [Route("/error")]
       public IActionResult Error()
       {
        // 500 internal serve error
        return Problem();
       }
    }
}