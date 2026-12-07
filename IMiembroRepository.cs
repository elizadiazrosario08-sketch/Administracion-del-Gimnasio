using AdministracionDelGimnasio.Models;

namespace AdministracionDelGimnasio.Repository;

public interface IMiembroRepository
{
    void Agregar(Miembro miembro);
    List<Miembro> ObtenerTodos();
    bool Actualizar(Miembro miembro);
    bool Eliminar(int id);
}
