using Boleteria.Core.Models;
using MongoDB.Bson;

namespace Boleteria.Application.Interfaces.Services
{
    public interface IPremioService
    {
        Task CrearPremioAsync(ObjectId boletaId, PremioEmbebido premio);
        Task EliminarPremioAsync(ObjectId boletaId);
    }
}