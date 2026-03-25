using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Core.Models;
using Boleteria.Infrastructure.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

public class TemaRepository : ITemaRepository
{
    private readonly IMongoCollection<Tema> _collection;

    public TemaRepository()
    {
        var context = new MongoDbContext();
        _collection = context.GetCollection<Tema>("Temas");
    }

    public async Task<List<Tema>> GetTodosAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }
    public async Task<List<Tema>> GetActivosAsync()
    {
        return await _collection
            .Find(t => t.Activo == true)
            .ToListAsync();
    }

    public async Task<Tema?> GetPorIdAsync(ObjectId id)
    {
        return await _collection.Find(x => x._Id == id).FirstOrDefaultAsync();
    }

    public async Task CrearAsync(Tema tema)
    {
        await _collection.InsertOneAsync(tema);
    }

    public async Task ActualizarAsync(Tema tema)
    {
        await _collection.ReplaceOneAsync(x => x._Id == tema._Id, tema);
    }

    public async Task EliminarAsync(ObjectId id)
    {
        await _collection.DeleteOneAsync(x => x._Id == id);
    }
    public async Task<Tema?> GetTemaActivoAsync()
    {
        return await _collection
            .Find(t => t.Activo == true)
            .FirstOrDefaultAsync();
    }
}