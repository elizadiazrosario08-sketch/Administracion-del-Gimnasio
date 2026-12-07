using Microsoft.Data.Sqlite;

namespace AdministracionDelGimnasio.Database;

public class DatabaseInitializer
{
    public string ConnectionString { get; } =
        new SqliteConnectionStringBuilder { DataSource = "Database/gimnasio.db" }.ToString();

    public void Initialize()
    {
        Directory.CreateDirectory("Database");
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            PRAGMA foreign_keys = ON;
            CREATE TABLE IF NOT EXISTS Membresias (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                NombrePlan TEXT NOT NULL,
                DuracionMeses INTEGER NOT NULL,
                Precio REAL NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Miembros (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Apellido TEXT NOT NULL,
                Telefono TEXT NOT NULL,
                FechaInscripcion TEXT NOT NULL,
                MembresiaId INTEGER NOT NULL,
                FOREIGN KEY (MembresiaId) REFERENCES Membresias(Id)
            );
            INSERT INTO Membresias (NombrePlan, DuracionMeses, Precio)
            SELECT 'Mensual', 1, 1500 WHERE NOT EXISTS (SELECT 1 FROM Membresias);
            INSERT INTO Membresias (NombrePlan, DuracionMeses, Precio)
            SELECT 'Trimestral', 3, 4000 WHERE (SELECT COUNT(*) FROM Membresias) = 1;
            INSERT INTO Membresias (NombrePlan, DuracionMeses, Precio)
            SELECT 'Semestral', 6, 7500 WHERE (SELECT COUNT(*) FROM Membresias) = 2;
            INSERT INTO Membresias (NombrePlan, DuracionMeses, Precio)
            SELECT 'Anual', 12, 14000 WHERE (SELECT COUNT(*) FROM Membresias) = 3;
        ";
        command.ExecuteNonQuery();
    }
}
