using MongoDB.Driver;

namespace Recept.Data
{
    /// <summary>
    /// Skapar anslutningen till MongoDB på ett ställe, så att alla repositories
    /// delar samma inställningar (connectionstring, databasnamn och timeout).
    /// </summary>
    public class MongoContext
    {
        // Databasnamnet ligger i koden eftersom läraren bara sätter connectionstringen
        private const string DatabaseName = "recept";

        // Kort timeout så att användaren inte väntar 30 sekunder om servern ligger nere
        private const int TimeoutSeconds = 5;

        private readonly IMongoDatabase _database;

        public MongoContext(IConfiguration configuration)
        {
            string? connectionString = configuration["DB_CONNECTION"];
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "DB_CONNECTION saknas. Sätt den med dotnet user-secrets.");
            }

            MongoClientSettings settings = MongoClientSettings.FromConnectionString(connectionString);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(TimeoutSeconds);

            _database = new MongoClient(settings).GetDatabase(DatabaseName);
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }
    }
}
