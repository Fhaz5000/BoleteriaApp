using MongoDB.Driver;
using Boleteria.Core.Models;
using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Infrastructure.Persistence;

namespace Boleteria.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IMongoCollection<Usuario> _collection;

        public UsuarioRepository()
        {
            var context = new MongoDbContext();
            _collection = context.GetCollection<Usuario>("usuarios");
        }

        public Usuario GetByUsername(string username)
        {
            return _collection.Find(x => x.Username == username)
                              .FirstOrDefault();
        }

        public void Insert(Usuario usuario)
        {
            _collection.InsertOne(usuario);
        }
    }
}
