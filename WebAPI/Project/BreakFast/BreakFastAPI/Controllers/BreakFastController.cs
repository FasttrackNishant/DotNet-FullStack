using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using Breakfast.Contracts.BreakFast;
using BreakFastAPI.Models;
using BreakFastAPI.ServiceErrors;
using BreakFastAPI.Services;
using ErrorOr;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;

namespace BreakFastAPI.Controllers
{
    public class BreakFastController : ApiController
    {
        private readonly IBreakfastService _breakFastService;

        public BreakFastController(IBreakfastService breakfastService)
        {
            _breakFastService = breakfastService;
        }

        [HttpPost]
        public IActionResult CreateBreakFast(CreateBreakfastRequest request)
        {
            //getting data to the system
            var breakfast = new BreakfastModel(
                Guid.NewGuid(),
                request.Name,
                request.Description,
                request.StartDateTime,
                request.EndDateTime,
                DateTime.UtcNow,
                request.Savory,
                request.Sweet
            );

            // save breakfast to db
            _breakFastService.CreateBreakfast(breakfast);
            //converting to our response
            var response = new BreakFastResponse(
                breakfast.Id,
                breakfast.Name,
                breakfast.Description,
                breakfast.StartDateTime,
                breakfast.EndDateTime,
                breakfast.LastModifiedDateTime,
                breakfast.Savory,
                breakfast.Sweet

            );

            return CreatedAtAction(
                nameof(GetBreakfast),
                new { id = breakfast.Id },
                value: response
                );
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetBreakfast(Guid id)
        {   Console.WriteLine($"this is called");
            ErrorOr<BreakfastModel> getBreakFastResult = _breakFastService.GetBreakfast(id);
            Console.WriteLine($"{getBreakFastResult}");
        
            return getBreakFastResult.Match(
                breakfast => Ok(MapBreakfastResponse(breakfast)),
                errors => Problem(errors));

            // if(getBreakFastResult.IsError && getBreakFastResult.FirstError == Errors.BreakFast.NotFound)
            // {
            //     return NotFound();
            // }

            // var breakfast = getBreakFastResult.Value;

            // BreakFastResponse response = NewMethod(breakfast);  

            // return Ok(response);
        }



        [HttpPut("{id:guid}")]
        public IActionResult UpsertBreakfast(Guid id, UpsertBreakFastRequest request)
        {
            var breakfast = new BreakfastModel(
               id,
               request.Name,
               request.Description,
               request.StartDateTime,
               request.EndDateTime,
               DateTime.UtcNow,
               request.Savory,
               request.Sweet
           );
            Console.WriteLine($"{request.Name}");

            _breakFastService.UpsertBreakfast(breakfast);

            //return 201 if new created

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteBreakfast(Guid id)
        {
            _breakFastService.DeleteBreakfast(id);
            return NoContent();
        }

        private static BreakFastResponse MapBreakfastResponse(BreakfastModel breakfast)
        {
            return new BreakFastResponse(
                breakfast.Id,
                breakfast.Name,
                breakfast.Description,
                breakfast.StartDateTime,
                breakfast.EndDateTime,
                breakfast.LastModifiedDateTime,
                breakfast.Savory,
                breakfast.Sweet
            );
        }

    }
}