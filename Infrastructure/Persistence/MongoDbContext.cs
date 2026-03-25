using MongoDB.Driver;

namespace Boleteria.Infrastructure.Persistence
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext()
        {
            var client = new MongoClient("mongodb+srv://boleteria_user:Emily24Mongo@cluster0.nxaw20n.mongodb.net/?appName=Cluster0");
            _database = client.GetDatabase("BoleteriaDB");
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }
    }
}
