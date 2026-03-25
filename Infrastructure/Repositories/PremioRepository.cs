using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Core.Models;
using Boleteria.Infrastructure.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Boleteria.Infrastructure.Repositories
{
    public class PremioRepository : IPremioRepository
    {
        private readonly IMongoCollection<Boleta> _collection;

        public PremioRepository()
        {
            var context = new MongoDbContext();
            _collection = context.GetCollection<Boleta>("boletas");
        }

        public async Task CrearAsync(ObjectId boletaId, PremioEmbebido premio)
        {
            var filtro = Builders<Boleta>.Filter.Eq(b => b.Id, boletaId);
            var update = Builders<Boleta>.Update.Set(b => b.Premio, premio);
            await _collection.UpdateOneAsync(filtro, update);
        }

        public async Task EliminarAsync(ObjectId boletaId)
        {
            var filtro = Builders<Boleta>.Filter.Eq(b => b.Id, boletaId);
            var update = Builders<Boleta>.Update.Unset(b => b.Premio);
            await _collection.UpdateOneAsync(filtro, update);
        }
    }
}