using Boleteria.Core.Models;
using MongoDB.Bson;
using System.Threading.Tasks;

namespace Boleteria.Application.Interfaces.Services
{
    public interface ITemaService
    {
        Task<List<Tema>> GetTodosAsync();
        Task GuardarAsync(Tema tema);
        Task EliminarAsync(ObjectId id);
        Task<List<Tema>> GetActivosAsync();
        Task<Tema?> GetTemaActivoAsync();
    }
}
