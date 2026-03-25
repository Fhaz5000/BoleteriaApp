using System.Linq;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Boleteria.Core.Models
{
    public class Boleta
    {
        // =============================
        // ID DOCUMENTO MONGO
        // =============================
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId Id { get; set; }

        // =============================
        // RELACIÓN CON SORTEO
        // =============================
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId SorteoId { get; set; }

        // =============================
        // ESTADO
        // =============================
        public BoletaEstado Estado { get; set; } = BoletaEstado.Disponible;

        // =============================
        // PRECIO
        // =============================
        public decimal Precio { get; set; }

        // =============================
        // FECHAS
        // =============================
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaVenta { get; set; }

        public PremioEmbebido? Premio { get; set; }

        // =============================
        // GEOLOCALIZACIÓN
        // =============================
        public double? Latitud { get; set; }
        public double? Longitud { get; set; }

        // =============================
        // NÚMEROS (OPORTUNIDADES)
        // =============================
        public List<BoletaNumero> Numeros { get; set; } = new List<BoletaNumero>();

        // =============================
        // DATOS DEL COMPRADOR
        // =============================
        public string? Identificacion { get; set; }
        public string? Nombre { get; set; }

        // =============================
        // CONTENIDO QR
        // =============================
        [BsonIgnore]
        public string CodigoQRData =>
            Convert.ToBase64String(
                System.Text.Encoding.UTF8
                .GetBytes($"{SorteoId}|{Id}")
            );

        // 👇 ESTA ES LA NUEVA PROPIEDAD
        public string NumerosTexto
        {
            get
            {
                if (Numeros == null || Numeros.Count == 0)
                    return string.Empty;

                return string.Join(", ", Numeros.Select(n => n.Numero));
            }
        }
    }

}
