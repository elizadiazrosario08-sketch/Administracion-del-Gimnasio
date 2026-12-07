namespace AdministracionDelGimnasio.Models;

public class Miembro
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Telefono { get; set; } = "";
    public DateTime FechaInscripcion { get; set; }
    public int MembresiaId { get; set; }
    public string NombrePlan { get; set; } = "";
}
