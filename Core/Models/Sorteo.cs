using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Boleteria.Core.Models
{
    public class Sorteo
    {
        [BsonId]
        public ObjectId _Id { get; set; }

        public string Nombre { get; set; } 
        public DateTime FechaEvento { get; set; }
        public int Valor { get; set; }
        public int OportunidadesPorBoleta { get; set; }

        public int CantidadCifras { get; set; } = 4;


        // Referencia al ID del Tema creado en el otro módulo
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId TemaId { get; set; }

        public bool Activo { get; set; }

        public bool EstaEliminado { get; set; } = false;
        // 👇 SOLO PARA UI (NO MONGO)
        [BsonIgnore]
        public string TemaNombre { get; set; }
    }
}