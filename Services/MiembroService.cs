using MascrisGymManager.Models;
using MascrisGymManager.Repository;

namespace MascrisGymManager.Services;

public class MiembroService
{
    private readonly MiembroRepository _repository;
    private readonly MembresiaRepository _membresias;

    public MiembroService(
        MiembroRepository repository,
        MembresiaRepository membresias)
    {
        _repository = repository;
        _membresias = membresias;
    }

    public void Registrar(Miembro miembro)
    {
        Validar(miembro);
        _repository.Registrar(miembro);
    }

    public List<Miembro> Listar()
    {
        return _repository.Listar();
    }

    public bool Actualizar(Miembro miembro)
    {
        Validar(miembro);
        return _repository.Actualizar(miembro);
    }

    public bool Eliminar(int id)
    {
        return _repository.Eliminar(id);
    }

    private void Validar(Miembro miembro)
    {
        if (string.IsNullOrWhiteSpace(miembro.Nombre))
            throw new Exception("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(miembro.Apellido))
            throw new Exception("El apellido es obligatorio.");

        if (!_membresias.Listar().Any(
            m => m.Id == miembro.MembresiaId))
            throw new Exception("La membresia no existe.");
    }
}