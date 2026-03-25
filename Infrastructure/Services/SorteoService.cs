using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Text;

namespace Boleteria.Infrastructure.Services
{
    public class SorteoService : ISorteoService
    {
        private readonly ISorteoRepository _repository;

        public SorteoService(ISorteoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Sorteo?> GetPorIdAsync(ObjectId id)
        {
            return await _repository.GetPorIdAsync(id);
        }
    }
}
