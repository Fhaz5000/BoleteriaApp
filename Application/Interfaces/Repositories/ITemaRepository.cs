using Boleteria.Core.Models;
using MongoDB.Bson;

namespace Boleteria.Application.Interfaces.Repositories
{
    public interface ITemaRepository
    {
        Task<List<Tema>> GetTodosAsync();
        Task<List<Tema>> GetActivosAsync();
        Task<Tema?> GetTemaActivoAsync();
        Task<Tema?> GetPorIdAsync(ObjectId id);
        Task CrearAsync(Tema tema);
        Task ActualizarAsync(Tema tema);
        Task EliminarAsync(ObjectId id);

    }
}