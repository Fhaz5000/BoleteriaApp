using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using Boleteria.Infrastructure.Pdf;
using Microsoft.Extensions.Configuration;

namespace Boleteria.Infrastructure.Services
{
    public class PdfService : IPdfService
    {
        private readonly ITemaService _temaService;
        private readonly string _hmacKey;

        public PdfService(ITemaService temaService, IConfiguration configuration)
        {
            _temaService = temaService;
            _hmacKey = configuration["Seguridad:HmacKey"]
                ?? throw new InvalidOperationException("La clave 'Seguridad:HmacKey' no está configurada en appsettings.");
        }

        public async Task GenerarBoletasPdfAsync(string ruta, List<Boleta> boletas, List<Sorteo> sorteos)
        {
            var generator = new BoletaPdfGenerator(_temaService, _hmacKey);
            await generator.Generar(ruta, boletas, sorteos);
        }
    }
}