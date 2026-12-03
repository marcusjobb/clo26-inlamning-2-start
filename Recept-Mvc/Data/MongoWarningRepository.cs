using MongoDB.Bson;
using MongoDB.Driver;
using Recept.Services;

namespace Recept.Data
{
    //Sparar visade varningar i MongoDB så de inte visas igen efter omstart
    public class MongoWarningRepository : IWarningRepository
    {
        private const string CollectionName = "shown_warnings";
        private readonly IMongoCollection<ShownWarning> _warnings;
        public MongoWarningRepository(MongoContext context)
        {
            _warnings = context.GetCollection<ShownWarning>(CollectionName);
        }
        public bool HasBeenWarned(int categoryId, DateOnly monday)
        {
            return _warnings.CountDocuments(SameCategoryAndWeek(categoryId, monday)) > 0;
        }
        public void MarkAsWarned(int categoryId, DateOnly monday)
        {
            _warnings.InsertOne(new ShownWarning { CategoryId = categoryId, WeekStart = monday });
        }
        private static FilterDefinition<ShownWarning> SameCategoryAndWeek(int categoryId, DateOnly monday)
        {
            FilterDefinition<ShownWarning> sameCategory = Builders<ShownWarning>.Filter.Eq(w => w.CategoryId, categoryId);
            FilterDefinition<ShownWarning> sameWeek = Builders<ShownWarning>.Filter.Eq(w => w.WeekStart, monday);

            return sameCategory & sameWeek;
        }
    }
    //Dokumentets form i databasen:
    public class ShownWarning
    {
        public ObjectId Id { get; set; }
        public int CategoryId { get; set; }
        public DateOnly WeekStart { get; set; }
    }
}
