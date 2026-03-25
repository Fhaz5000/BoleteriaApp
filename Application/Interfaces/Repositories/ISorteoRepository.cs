using Boleteria.Core.Models;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boleteria.Application.Interfaces.Repositories
{
    public interface ISorteoRepository
    {
        Task<List<Sorteo>> ObtenerActivosAsync();
        Task<Sorteo?> ObtenerPorIdAsync(Guid id);

        Task<Sorteo?> GetPorIdAsync(ObjectId id);
    }
}
