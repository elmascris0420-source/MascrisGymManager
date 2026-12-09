using MascrisGymManager.Models;
using MascrisGymManager.Repository;

namespace MascrisGymManager.Services;

public class MembresiaService
{
    private readonly MembresiaRepository _repository;

    public MembresiaService(MembresiaRepository repository)
    {
        _repository = repository;
    }

    public void Registrar(Membresia membresia)
    {
        Validar(membresia);
        _repository.Registrar(membresia);
    }

    public List<Membresia> Listar()
    {
        return _repository.Listar();
    }

    public bool Actualizar(Membresia membresia)
    {
        Validar(membresia);
        return _repository.Actualizar(membresia);
    }

    public bool Eliminar(int id)
    {
        return _repository.Eliminar(id);
    }

    private void Validar(Membresia membresia)
    {
        if (string.IsNullOrWhiteSpace(membresia.NombrePlan))
            throw new Exception("El nombre es obligatorio.");

        if (membresia.Precio < 0)
            throw new Exception("El precio no puede ser negativo.");

        if (membresia.DuracionDias <= 0)
            throw new Exception("La duracion debe ser mayor que cero.");
    }
}