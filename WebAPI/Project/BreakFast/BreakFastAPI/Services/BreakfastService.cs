using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BreakFastAPI.Models;
using BreakFastAPI.ServiceErrors;
using ErrorOr;

namespace BreakFastAPI.Services
{
    public class BreakfastService : IBreakfastService
    {
        private static readonly Dictionary<Guid, BreakfastModel> _breakfasts = new();
        public void CreateBreakfast(BreakfastModel breakfast)
        {
            _breakfasts.Add(breakfast.Id, breakfast);
        }

        public ErrorOr<BreakfastModel> GetBreakfast(Guid id)
        {
            if (_breakfasts.TryGetValue(id, out var breakfast))
            {
                return breakfast;
            }
            return Errors.BreakFast.NotFound;
        }

        public void UpsertBreakfast(BreakfastModel breakfast)
        {
            _breakfasts[breakfast.Id] = breakfast;
        }

        public void DeleteBreakfast(Guid id)
        {
            _breakfasts.Remove(id);
        }
    }
}