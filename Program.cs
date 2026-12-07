using AdministracionDelGimnasio.Database;
using AdministracionDelGimnasio.Repository;
using AdministracionDelGimnasio.Screens;
using AdministracionDelGimnasio.Services;

var database = new DatabaseInitializer();
database.Initialize();

IMembresiaRepository membresiaRepository = new SQLiteMembresiaRepository(database.ConnectionString);
IMiembroRepository miembroRepository = new SQLiteMiembroRepository(database.ConnectionString);

var membresiaService = new MembresiaService(membresiaRepository);
var miembroService = new MiembroService(miembroRepository);
var menu = new MenuPrincipal(miembroService, membresiaService);
menu.Mostrar();
