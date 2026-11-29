using MongoDB.Driver;
using Recept.Models;
using Recept.Services;

namespace Recept.Data
{
    public class MongoMealPlanRepository : IMealPlanRepository
    {
        private const int DaysInWeek = 7;
        private readonly IMongoCollection<PlannedMeal> _meals;
        public MongoMealPlanRepository(IMongoCollection<PlannedMeal> meals)
        {
            _meals = meals;
        }
        public void Add(PlannedMeal meal)
        {
            PlannedMeal? last = _meals.Find(FilterDefinition<PlannedMeal>.Empty).
                SortByDescending(m => m.Id).
                FirstOrDefault();
            meal.Id = (last?.Id ?? 0) + 1;
            _meals.InsertOne(meal);
        }
        public List<PlannedMeal> GetByWeek(DateOnly monday)
        {
            DateOnly nextMonday = monday.AddDays(DaysInWeek);
            FilterDefinition<PlannedMeal> filter = Builders<PlannedMeal>.Filter.
                Gte(m => m.Date, monday)
                & Builders<PlannedMeal>.Filter.Lt(m => m.Date, nextMonday);
            return _meals.Find(filter).
                SortBy(m => m.Date).ToList();


        }
    }
}
