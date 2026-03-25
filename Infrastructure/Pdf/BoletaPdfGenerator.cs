using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Boleteria.Infrastructure.Pdf
{
    public class BoletaPdfGenerator
    {
        private readonly ITemaService _temaService;
        private readonly string _hmacKey;

        public BoletaPdfGenerator(ITemaService temaService, string hmacKey)
        {
            _temaService = temaService;

            if (string.IsNullOrWhiteSpace(hmacKey))
                throw new ArgumentException("La clave HMAC no puede estar vacía.", nameof(hmacKey));

            _hmacKey = hmacKey;
        }

        public async Task Generar(string ruta, List<Boleta> boletas, List<Sorteo> sorteos)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var temaActivo = await _temaService.GetTemaActivoAsync();

            Document.Create(container =>
            {
                // Recorremos la lista de boletas en grupos de 6
                for (int i = 0; i < boletas.Count; i += 6)
                {
                    var grupo = boletas.GetRange(i, Math.Min(6, boletas.Count - i));

                    container.Page(page =>
                    {
                        page.Margin(20);

                        page.Content().Grid(grid =>
                        {
                            grid.Columns(2);
                            grid.Spacing(10);

                            foreach (var boleta in grupo)
                            {
                                var sorteo = sorteos.FirstOrDefault(s => s._Id == boleta.SorteoId);

                                grid.Item().Element(c =>
                                    CrearBoleta(c, boleta, temaActivo, sorteo));
                            }
                        });

                        page.Footer()
                            .AlignCenter()
                            .Text(text =>
                            {
                                text.Span("Página ");
                                text.CurrentPageNumber();
                                text.Span(" de ");
                                text.TotalPages();
                            });
                    });
                }
            })
            .GeneratePdf(ruta);
        }

        private void CrearBoleta(IContainer container, Boleta boleta, Tema? tema, Sorteo? sorteo)
        {
            var colombia = new CultureInfo("es-CO");

            string colorTexto = Colors.Black;
            string fondo = Colors.White;

            container
            .Border(1)
            .Background(fondo)
            .Padding(10)
            .Column(content =>
            {
                content.Spacing(5);

                // Título del sorteo
                content.Item()
                       .Text((sorteo?.Nombre ?? "SORTEO DESCONOCIDO").ToUpper()
                       .ToUpper(new CultureInfo("es-CO")))
                       .FontColor(colorTexto)
                       .Bold()
                       .AlignCenter()
                       .FontSize(14);

                content.Item().Row(row =>
                {
                    // Token HMAC compacto — QR más pequeño y rápido de escanear
                    var token = GenerarTokenCompacto(boleta,sorteo);

                    row.RelativeItem(1)
                       .Padding(5)
                       .Image(GenerarQr($"https://qrboleto.gt.tc/?token={token}"));

                    // Datos de la boleta
                    row.RelativeItem(1)
                       .Column(c =>
                       {
                           c.Spacing(2);

                           foreach (var numero in boleta.Numeros)
                           {
                               c.Item()
                                .Text(numero.Numero)
                                .FontColor(colorTexto)
                                .FontSize(18)
                                .AlignCenter()
                                .Bold();
                           }

                           c.Item().Text($"Fecha: {boleta.FechaCreacion:yyyy-MM-dd}")
                                   .FontColor(colorTexto)
                                   .FontSize(9)
                                   .AlignCenter();

                           c.Item().Text($"Valor: {sorteo?.Valor.ToString("C0", colombia)}")
                                   .FontColor(colorTexto)
                                   .FontSize(10)
                                   .AlignCenter()
                                   .Bold();

                           c.Item().Text("Caducidad: 1 día")
                                   .FontColor(colorTexto)
                                   .FontSize(8)
                                   .AlignCenter();
                       });
                });

                // Texto inferior del tema
                if (!string.IsNullOrWhiteSpace(tema?.TextoInferior))
                {
                    content.Item()
                           .PaddingTop(5)
                           .Background(Colors.Yellow.Lighten2)
                           .Padding(3)
                           .Text("📞" + tema.TextoInferior)
                           .FontColor(colorTexto)
                           .AlignCenter()
                           .FontSize(9)
                           .Bold();
                }
            });
        }

        /// <summary>
        /// Genera un token HMAC-SHA256 compacto y URL-safe.
        /// Formato: {boletaId}|{sorteoId}|{expiresUnix}|{firma16bytes}
        /// Mucho más corto que JWT → QR menos denso → escaneo más rápido.
        /// </summary>
        private string GenerarTokenCompacto(Boleta boleta,Sorteo sorteo)
        {
            var boletaId = boleta.Id.ToString();
            var sorteoId = boleta.SorteoId.ToString();
            var fechaEvento = sorteo.FechaEvento; 
            var medianoche = fechaEvento.Date.AddDays(1);
            var expira = new DateTimeOffset(medianoche).ToUnixTimeSeconds();

            var payload = $"{boletaId}|{sorteoId}|{expira}";

            var keyBytes = Encoding.UTF8.GetBytes(_hmacKey);
            using var hmac = new HMACSHA256(keyBytes);
            var hashCompleto = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));

            // Truncamos a 16 bytes (128 bits) — seguro y compacto
            var firma = Convert.ToBase64String(hashCompleto, 0, 16)
                               .Replace("+", "-")
                               .Replace("/", "_")
                               .Replace("=", ""); // URL-safe sin encoding adicional

            return $"{payload}|{firma}";
        }

        /// <summary>
        /// Verifica un token HMAC recibido al escanear el QR.
        /// Retorna (válido, boletaId, sorteoId) para que el servidor consulte la boleta.
        /// </summary>
        public (bool Valido, string? BoletaId, string? SorteoId) VerificarToken(string tokenRaw)
        {
            try
            {
                var partes = tokenRaw.Split('|');
                if (partes.Length != 4)
                    return (false, null, null);

                var boletaId = partes[0];
                var sorteoId = partes[1];
                var expiraStr = partes[2];
                var firmaRecibida = partes[3];

                // Verificar expiración
                if (!long.TryParse(expiraStr, out var expira))
                    return (false, null, null);

                if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expira)
                    return (false, null, null);

                // Recomponer payload y calcular firma esperada
                var payload = $"{boletaId}|{sorteoId}|{expiraStr}";
                var keyBytes = Encoding.UTF8.GetBytes(_hmacKey);
                using var hmac = new HMACSHA256(keyBytes);
                var firmaEsperada = Convert.ToBase64String(
                    hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)), 0, 16)
                    .Replace("+", "-")
                    .Replace("/", "_")
                    .Replace("=", "");

                // Comparación en tiempo constante para evitar timing attacks
                var valido = CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(firmaRecibida),
                    Encoding.UTF8.GetBytes(firmaEsperada));

                return valido
                    ? (true, boletaId, sorteoId)
                    : (false, null, null);
            }
            catch
            {
                return (false, null, null);
            }
        }

        private byte[] GenerarQr(string texto)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(texto, QRCodeGenerator.ECCLevel.Q);
            using var qr = new PngByteQRCode(data);
            return qr.GetGraphic(5);
        }
        private string ObtenerColorFondo(string? nombreTema)
        {
            if (string.IsNullOrWhiteSpace(nombreTema))
                return Colors.Grey.Lighten3;

            return nombreTema.ToLower() switch
            {
                "amarillo" => Colors.Yellow.Lighten2,
                "azul" => Colors.Blue.Lighten2,
                "rojo" => Colors.Red.Lighten2,
                "verde" => Colors.Green.Lighten2,
                "negro" => Colors.Black,
                "blanco" => Colors.White,
                _ => Colors.Grey.Lighten3
            };
        }
        private string ObtenerColorTexto(string fondo)
        {
            return fondo switch
            {
                // Fondos oscuros → texto blanco
                var f when f == Colors.Black
                          || f == Colors.Blue.Darken2
                          || f == Colors.Red.Darken2
                          || f == Colors.Green.Darken2
                    => Colors.White,

                // Fondos claros → texto negro
                _ => Colors.Black
            };
        }
    }
}