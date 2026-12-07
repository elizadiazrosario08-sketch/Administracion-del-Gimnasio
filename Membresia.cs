namespace AdministracionDelGimnasio.Models;

public class Membresia
{
    public int Id { get; set; }
    public string NombrePlan { get; set; } = "";
    public int DuracionMeses { get; set; }
    public decimal Precio { get; set; }

    public override string ToString() => $"{NombrePlan} - {DuracionMeses} mes(es) - RD${Precio:N2}";
}
