using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Boleteria.Core.Models
{
    public class Tema
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId _Id { get; set; }

        public string Nombre { get; set; }
        public string Imagen { get; set; }
        public string ColorTexto{ get; set; }

        public string TextoPosterior { get; set; }
        public string TextoInferior { get; set; }

        public bool Activo { get; set; } = true;
    }
}