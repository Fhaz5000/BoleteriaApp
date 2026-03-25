using Boleteria.Core.Models;
using MongoDB.Bson;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Boleteria.Application.Interfaces.Services
{
    public interface IBoleteriaService
    {
        Task<List<Boleta>> ObtenerBoletasPorSorteoAsync(ObjectId sorteoId);

        Task<bool> ExistenBoletasAsync(ObjectId sorteoId);

        Task GenerarBoletasAsync(ObjectId sorteoId, decimal precio, int oportunidades,int cifras);


        //Task VenderBoletaAsync(string boletaId, double? lat = null, double? lng = null);

        //Task ValidarBoletaAsync(string boletaId);
    }
}
