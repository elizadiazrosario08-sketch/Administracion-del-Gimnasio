# Administración del Gimnasio

Aplicación de consola desarrollada en C# para administrar miembros y consultar los planes de membresía de un gimnasio.

## Tecnologías
- C# y .NET 10
- Spectre.Console para la interfaz de consola
- SQLite para almacenar los datos
- ADO.NET mediante `Microsoft.Data.Sqlite` para ejecutar consultas SQL

## Arquitectura
- `Models/`: entidades Miembro y Membresia.
- `Database/`: inicialización de la base de datos y tablas.
- `Repository/`: acceso a datos mediante ADO.NET.
- `Services/`: validaciones y reglas de la aplicación.
- `Screens/`: menú e interacción con el usuario.

La inyección de dependencias se realiza por constructor. `Program.cs` crea las implementaciones y las entrega a los servicios y a la pantalla principal.

## Funciones
1. Registrar miembros.
2. Listar todos los miembros.
3. Actualizar los datos de un miembro.
4. Eliminar un miembro.
5. Consultar los planes de membresía.
6. Salir del sistema.

## Ejecución
Desde la carpeta donde está `AdministracionDelGimnasio.csproj`:

```bash
dotnet restore
dotnet run
```

La base de datos `gimnasio.db` se crea automáticamente en `Database/` al iniciar el programa.
