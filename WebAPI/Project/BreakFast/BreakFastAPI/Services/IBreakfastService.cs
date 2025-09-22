using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Breakfast.Contracts.BreakFast;
using BreakFastAPI.Models;
using ErrorOr;

namespace BreakFastAPI.Services
{
    public interface IBreakfastService
    {
        void CreateBreakfast(BreakfastModel request);
        void DeleteBreakfast(Guid id);
        ErrorOr<BreakfastModel> GetBreakfast(Guid id);
        void UpsertBreakfast(BreakfastModel breakfast);
    }
}