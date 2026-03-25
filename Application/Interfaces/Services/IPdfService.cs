using Boleteria.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Boleteria.Application.Interfaces.Services
{
    public interface IPdfService
    {
        Task GenerarBoletasPdfAsync(string ruta, List<Boleta> boletas,List<Sorteo> sorteos);
    }
}
