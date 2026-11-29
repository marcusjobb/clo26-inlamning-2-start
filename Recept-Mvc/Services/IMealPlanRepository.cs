using Recept.Models;

namespace Recept.Services
{
    //Kontrakt mellan databasen och veckoplanen
    public interface IMealPlanRepository
    {
        void Add(PlannedMeal meal);
        List<PlannedMeal> GetByWeek(DateOnly monday);
    }
}
