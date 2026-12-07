using AdministracionDelGimnasio.Models;
using AdministracionDelGimnasio.Repository;

namespace AdministracionDelGimnasio.Services;

public class MiembroService
{
    private readonly IMiembroRepository _repository;

    public MiembroService(IMiembroRepository repository) => _repository = repository;

    public void Registrar(Miembro miembro)
    {
        Validar(miembro);
        _repository.Agregar(miembro);
    }

    public List<Miembro> Listar() => _repository.ObtenerTodos();

    public bool Actualizar(Miembro miembro)
    {
        Validar(miembro);
        return _repository.Actualizar(miembro);
    }

    public bool Eliminar(int id)
    {
        if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");
        return _repository.Eliminar(id);
    }

    private static void Validar(Miembro miembro)
    {
        if (string.IsNullOrWhiteSpace(miembro.Nombre) ||
            string.IsNullOrWhiteSpace(miembro.Apellido) ||
            string.IsNullOrWhiteSpace(miembro.Telefono))
            throw new ArgumentException("Nombre, apellido y teléfono son obligatorios.");
        if (miembro.MembresiaId <= 0)
            throw new ArgumentException("Debe seleccionar una membresía.");
    }
}
