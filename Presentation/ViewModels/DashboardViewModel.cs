using Boleteria.Infrastructure.Repositories;
using Boleteria.Presentation.ViewModels;
using System.Linq;
using System.Threading.Tasks;

public class DashboardViewModel : BaseViewModel
{
    private readonly SorteoRepository _sorteoRepo;
    private readonly BoletaRepository _boletaRepo;

    private int _totalSorteos;
    public int TotalSorteos
    {
        get => _totalSorteos;
        set => SetProperty(ref _totalSorteos, value);
    }

    private int _totalBoletas;
    public int TotalBoletas
    {
        get => _totalBoletas;
        set => SetProperty(ref _totalBoletas, value);
    }

    private decimal _ingresosProyectados;
    public decimal IngresosProyectados
    {
        get => _ingresosProyectados;
        set => SetProperty(ref _ingresosProyectados, value);
    }

    public DashboardViewModel()
    {
        _sorteoRepo = new SorteoRepository();
        _boletaRepo = new BoletaRepository();

        _ = CargarDatos();
    }

    private async Task CargarDatos()
    {
        var sorteos = await _sorteoRepo.GetActivosAsync();
        var boletas = await _boletaRepo.GetAllAsync();

        TotalSorteos = sorteos.Count();
        TotalBoletas = boletas.Count();

        
    }
}