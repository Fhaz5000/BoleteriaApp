using Boleteria.Core.Models;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boleteria.Application.Interfaces.Services
{
    public interface ISorteoService
    {
        Task<Sorteo?> GetPorIdAsync(ObjectId id);
    }
}
