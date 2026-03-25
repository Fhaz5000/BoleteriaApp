using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using MongoDB.Bson;

public class TemaService : ITemaService
{
    private readonly ITemaRepository _repository;

    public TemaService(ITemaRepository repository)
    {
        _repository = repository;
    }

    // 🔹 Obtener todos
    public async Task<List<Tema>> GetTodosAsync()
    {
        return await _repository.GetTodosAsync();
    }

    // 🔹 Obtener activos
    public async Task<List<Tema>> GetActivosAsync()
    {
        return await _repository.GetActivosAsync();
    }

    // 🔹 Obtener un solo tema activo
    public async Task<Tema?> GetTemaActivoAsync()
    {
        return await _repository.GetTemaActivoAsync();
    }

    // 🔹 Guardar (crear o actualizar)
    public async Task GuardarAsync(Tema tema)
    {
        if (tema._Id == ObjectId.Empty)
            await _repository.CrearAsync(tema);
        else
            await _repository.ActualizarAsync(tema);
    }

    // 🔹 Eliminar
    public async Task EliminarAsync(ObjectId id)
    {
        await _repository.EliminarAsync(id);
    }
}