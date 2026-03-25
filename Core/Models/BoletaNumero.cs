using MongoDB.Bson.Serialization.Attributes;

namespace Boleteria.Core.Models
{
    public class BoletaNumero
    {
        public String Numero { get; set; }

        public bool EsGanador { get; set; } = false;
    }
}
