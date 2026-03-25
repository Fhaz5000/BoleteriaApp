using Boleteria.Core.Models;
using MongoDB.Bson;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Boleteria.Application.Interfaces.Repositories
{
    public interface IBoletaRepository
    {
        Task<List<Boleta>> ObtenerPorSorteoAsync(ObjectId sorteoId);

        Task<Boleta> ObtenerPorIdAsync(ObjectId id);

        Task InsertarMuchosAsync(IEnumerable<Boleta> boletas);

        Task CrearAsync(Boleta boleta);

        Task ActualizarAsync(Boleta boleta);
    }
}
