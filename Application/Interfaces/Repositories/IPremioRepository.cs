using Boleteria.Core.Models;
using MongoDB.Bson;

namespace Boleteria.Application.Interfaces.Repositories
{
    public interface IPremioRepository
    {
        Task CrearAsync(ObjectId boletaId, PremioEmbebido premio);
        Task EliminarAsync(ObjectId boletaId);
    }
}