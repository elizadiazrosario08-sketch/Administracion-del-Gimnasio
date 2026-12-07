using AdministracionDelGimnasio.Models;
using AdministracionDelGimnasio.Repository;

namespace AdministracionDelGimnasio.Services;

public class MembresiaService
{
    private readonly IMembresiaRepository _repository;

    public MembresiaService(IMembresiaRepository repository) => _repository = repository;

    public List<Membresia> Listar() => _repository.ObtenerTodas();
}
