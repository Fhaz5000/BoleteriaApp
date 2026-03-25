using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using MongoDB.Bson;

namespace Boleteria.Application.Services
{
    public class PremioService : IPremioService
    {
        private readonly IPremioRepository _repo;

        public PremioService(IPremioRepository repo) => _repo = repo;

        public Task CrearPremioAsync(ObjectId boletaId, PremioEmbebido premio)
            => _repo.CrearAsync(boletaId, premio);

        public Task EliminarPremioAsync(ObjectId boletaId)
            => _repo.EliminarAsync(boletaId);
    }
}