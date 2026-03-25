using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Core.Models;
using Boleteria.Infrastructure.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Boleteria.Infrastructure.Repositories
{
    public class BoletaRepository : IBoletaRepository
    {
        private readonly IMongoCollection<Boleta> _collection;

        public BoletaRepository()
        {
            var context = new MongoDbContext();
            _collection = context.GetCollection<Boleta>("boletas");
        }
        public async Task<List<Boleta>> GetAllAsync()
        {
            return await _collection
                .Find(_ => true)
                .ToListAsync();
        }

        public async Task<List<Boleta>> ObtenerPorSorteoAsync(ObjectId sorteoId)
        {
            return await _collection
                .Find(x => x.SorteoId == sorteoId)
                .ToListAsync();
        }

        public async Task<Boleta> ObtenerPorIdAsync(ObjectId id)
        {
            return await _collection
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task CrearAsync(Boleta boleta)
        {
            await _collection.InsertOneAsync(boleta);
        }

        public async Task ActualizarAsync(Boleta boleta)
        {
            await _collection.ReplaceOneAsync(x => x.Id == boleta.Id, boleta);
        }


        public async Task InsertarMuchosAsync(IEnumerable<Boleta> boletas)
        {
            if (boletas == null || !boletas.Any())
                throw new ArgumentException("La lista de boletas está vacía.");

            await _collection.InsertManyAsync(boletas);
        }
    }
}