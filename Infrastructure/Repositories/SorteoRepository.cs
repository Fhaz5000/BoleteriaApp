using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using Boleteria.Core.Models;
using Boleteria.Infrastructure.Helpers;
using Boleteria.Infrastructure.Persistence;
namespace Boleteria.Infrastructure.Repositories
{
    public class SorteoRepository
    {
        private readonly IMongoCollection<Sorteo> _collection;

        public SorteoRepository()
        {
            var context = new MongoDbContext();

            _collection = context.GetCollection<Sorteo>("sorteos");
        }

        public async Task<List<Sorteo>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<List<Sorteo>> GetActivosAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            return await _collection
                .Find(s => !s.EstaEliminado && s.FechaEvento >= today)
                .ToListAsync();
        }


        public async Task CreateAsync(Sorteo sorteo)
        {
            await _collection.InsertOneAsync(sorteo);
        }

        public async Task UpdateAsync(Sorteo sorteo)
        {
            await _collection.ReplaceOneAsync(x => x._Id == sorteo._Id, sorteo);
        }

        public async Task DeleteAsync(ObjectId id)
        {
            var filter = Builders<Sorteo>.Filter.Eq(s => s._Id, id);
            var update = Builders<Sorteo>.Update.Set(s => s.EstaEliminado, true);

            await _collection.UpdateOneAsync(filter, update);
        }
        public async Task<Sorteo?> GetPorIdAsync(ObjectId id)
        {
            var filtro = Builders<Sorteo>.Filter.Eq(s => s._Id, id)
                         & Builders<Sorteo>.Filter.Eq(s => s.EstaEliminado, false);

            return await _collection
                .Find(filtro)
                .FirstOrDefaultAsync();
        }
    }
}
