using AdministracionDelGimnasio.Models;
using Microsoft.Data.Sqlite;

namespace AdministracionDelGimnasio.Repository;

public class SQLiteMiembroRepository : IMiembroRepository
{
    private readonly string _connectionString;

    public SQLiteMiembroRepository(string connectionString) => _connectionString = connectionString;

    public void Agregar(Miembro miembro)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO Miembros
            (Nombre, Apellido, Telefono, FechaInscripcion, MembresiaId)
            VALUES ($nombre, $apellido, $telefono, $fecha, $membresiaId);";
        command.Parameters.AddWithValue("$nombre", miembro.Nombre);
        command.Parameters.AddWithValue("$apellido", miembro.Apellido);
        command.Parameters.AddWithValue("$telefono", miembro.Telefono);
        command.Parameters.AddWithValue("$fecha", miembro.FechaInscripcion.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$membresiaId", miembro.MembresiaId);
        command.ExecuteNonQuery();
    }

    public List<Miembro> ObtenerTodos()
    {
        var miembros = new List<Miembro>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT m.Id, m.Nombre, m.Apellido, m.Telefono,
            m.FechaInscripcion, m.MembresiaId, p.NombrePlan
            FROM Miembros m INNER JOIN Membresias p ON p.Id = m.MembresiaId
            ORDER BY m.Id;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            miembros.Add(new Miembro
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Apellido = reader.GetString(2),
                Telefono = reader.GetString(3),
                FechaInscripcion = DateTime.Parse(reader.GetString(4)),
                MembresiaId = reader.GetInt32(5),
                NombrePlan = reader.GetString(6)
            });
        }
        return miembros;
    }

    public bool Actualizar(Miembro miembro)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE Miembros SET Nombre=$nombre, Apellido=$apellido,
            Telefono=$telefono, FechaInscripcion=$fecha, MembresiaId=$membresiaId
            WHERE Id=$id;";
        command.Parameters.AddWithValue("$nombre", miembro.Nombre);
        command.Parameters.AddWithValue("$apellido", miembro.Apellido);
        command.Parameters.AddWithValue("$telefono", miembro.Telefono);
        command.Parameters.AddWithValue("$fecha", miembro.FechaInscripcion.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$membresiaId", miembro.MembresiaId);
        command.Parameters.AddWithValue("$id", miembro.Id);
        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Miembros WHERE Id=$id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }
}
