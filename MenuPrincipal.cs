using AdministracionDelGimnasio.Models;
using AdministracionDelGimnasio.Services;
using Spectre.Console;

namespace AdministracionDelGimnasio.Screens;

public class MenuPrincipal
{
    private readonly MiembroService _miembroService;
    private readonly MembresiaService _membresiaService;

    public MenuPrincipal(MiembroService miembroService, MembresiaService membresiaService)
    {
        _miembroService = miembroService;
        _membresiaService = membresiaService;
    }

    public void Mostrar()
    {
        bool continuar = true;
        while (continuar)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new FigletText("GIMNASIO").Centered().Color(Color.Green));
            AnsiConsole.MarkupLine("[bold yellow]ADMINISTRACIÓN DEL GIMNASIO[/]");
            var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Seleccione una opción:")
                    .AddChoices("Registrar miembro", "Listar miembros", "Actualizar miembro",
                                "Eliminar miembro", "Ver planes de membresía", "Salir"));

            try
            {
                switch (opcion)
                {
                    case "Registrar miembro": Registrar(); break;
                    case "Listar miembros": Listar(); break;
                    case "Actualizar miembro": Actualizar(); break;
                    case "Eliminar miembro": Eliminar(); break;
                    case "Ver planes de membresía": VerMembresias(); break;
                    case "Salir": continuar = false; break;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]No se pudo completar la operación: {Markup.Escape(ex.Message)}[/]");
            }

            if (continuar) AnsiConsole.MarkupLine("\n[grey]Presione una tecla para continuar...[/]");
            if (continuar) Console.ReadKey(true);
        }
        AnsiConsole.MarkupLine("[green]Gracias por utilizar el sistema.[/]");
    }

    private void Registrar()
    {
        var miembro = CapturarMiembro();
        _miembroService.Registrar(miembro);
        AnsiConsole.MarkupLine("[green]Miembro registrado correctamente.[/]");
    }

    private void Listar()
    {
        var miembros = _miembroService.Listar();
        if (miembros.Count == 0) { AnsiConsole.MarkupLine("[yellow]Todavía no hay miembros registrados.[/]"); return; }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID"); table.AddColumn("Nombre"); table.AddColumn("Apellido");
        table.AddColumn("Teléfono"); table.AddColumn("Inscripción"); table.AddColumn("Plan");
        foreach (var m in miembros)
            table.AddRow(m.Id.ToString(), m.Nombre, m.Apellido, m.Telefono,
                m.FechaInscripcion.ToString("dd/MM/yyyy"), m.NombrePlan);
        AnsiConsole.Write(table);
    }

    private void Actualizar()
    {
        int id = AnsiConsole.Ask<int>("ID del miembro que desea actualizar:");
        var existente = _miembroService.Listar().FirstOrDefault(m => m.Id == id);
        if (existente is null) { AnsiConsole.MarkupLine("[yellow]No existe un miembro con ese ID.[/]"); return; }
        var actualizado = CapturarMiembro();
        actualizado.Id = id;
        if (_miembroService.Actualizar(actualizado))
            AnsiConsole.MarkupLine("[green]Información actualizada correctamente.[/]");
        else
            AnsiConsole.MarkupLine("[yellow]No se encontró el miembro.[/]");
    }

    private void Eliminar()
    {
        int id = AnsiConsole.Ask<int>("ID del miembro que desea eliminar:");
        if (_miembroService.Eliminar(id))
            AnsiConsole.MarkupLine("[green]Miembro eliminado correctamente.[/]");
        else
            AnsiConsole.MarkupLine("[yellow]No existe un miembro con ese ID.[/]");
    }

    private void VerMembresias()
    {
        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID"); table.AddColumn("Plan"); table.AddColumn("Duración"); table.AddColumn("Precio");
        foreach (var p in _membresiaService.Listar())
            table.AddRow(p.Id.ToString(), p.NombrePlan, $"{p.DuracionMeses} mes(es)", $"RD${p.Precio:N2}");
        AnsiConsole.Write(table);
    }

    private Miembro CapturarMiembro()
    {
        var planes = _membresiaService.Listar();
        var plan = AnsiConsole.Prompt(
            new SelectionPrompt<Membresia>()
                .Title("Seleccione el plan de membresía:")
                .UseConverter(p => p.ToString())
                .AddChoices(planes));

        return new Miembro
        {
            Nombre = AnsiConsole.Ask<string>("Nombre:").Trim(),
            Apellido = AnsiConsole.Ask<string>("Apellido:").Trim(),
            Telefono = AnsiConsole.Ask<string>("Teléfono:").Trim(),
            FechaInscripcion = AnsiConsole.Ask("Fecha de inscripción (AAAA-MM-DD):", DateTime.Today),
            MembresiaId = plan.Id
        };
    }
}
