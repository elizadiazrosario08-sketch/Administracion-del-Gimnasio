using AdministracionDelGimnasio.Models;
using Microsoft.Data.Sqlite;

namespace AdministracionDelGimnasio.Repository;

public class SQLiteMembresiaRepository : IMembresiaRepository
{
    private readonly string _connectionString;

    public SQLiteMembresiaRepository(string connectionString) => _connectionString = connectionString;

    public List<Membresia> ObtenerTodas()
    {
        var membresias = new List<Membresia>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, NombrePlan, DuracionMeses, Precio FROM Membresias ORDER BY Id;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            membresias.Add(new Membresia
            {
                Id = reader.GetInt32(0),
                NombrePlan = reader.GetString(1),
                DuracionMeses = reader.GetInt32(2),
                Precio = Convert.ToDecimal(reader.GetDouble(3))
            });
        }
        return membresias;
    }
}
