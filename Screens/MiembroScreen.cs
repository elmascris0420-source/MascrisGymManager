using MascrisGymManager.Models;
using MascrisGymManager.Services;
using Spectre.Console;

namespace MascrisGymManager.Screens;

public class MiembroScreen
{
    private readonly MiembroService _service;
    private readonly MembresiaService _membresias;

    public MiembroScreen(
        MiembroService service,
        MembresiaService membresias)
    {
        _service = service;
        _membresias = membresias;
    }

    public void Mostrar()
    {
        while (true)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[cyan]GESTION DE MIEMBROS[/]"));

            var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Seleccione una opcion:")
                    .AddChoices(
                        "Registrar",
                        "Listar",
                        "Actualizar",
                        "Eliminar",
                        "Volver"));

            if (opcion == "Volver")
                return;

            try
            {
                switch (opcion)
                {
                    case "Registrar":
                        _service.Registrar(CapturarDatos());
                        AnsiConsole.MarkupLine(
                            "[green]Miembro registrado.[/]");
                        break;

                    case "Listar":
                        Listar();
                        break;

                    case "Actualizar":
                        Listar();
                        int id = AnsiConsole.Ask<int>(
                            "ID a actualizar:");

                        var miembro = CapturarDatos();
                        miembro.Id = id;

                        AnsiConsole.WriteLine(
                            _service.Actualizar(miembro)
                            ? "Miembro actualizado."
                            : "Miembro no encontrado.");
                        break;

                    case "Eliminar":
                        Listar();
                        int eliminar = AnsiConsole.Ask<int>(
                            "ID a eliminar:");

                        if (AnsiConsole.Confirm("Confirma?"))
                        {
                            AnsiConsole.WriteLine(
                                _service.Eliminar(eliminar)
                                ? "Miembro eliminado."
                                : "Miembro no encontrado.");
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine(
                    "[red]Error: " +
                    Markup.Escape(ex.Message) + "[/]");
            }

            AnsiConsole.WriteLine(
                "Presione Enter para continuar...");
            Console.ReadLine();
        }
    }

    private Miembro CapturarDatos()
    {
        var planes = _membresias.Listar();

        if (planes.Count == 0)
            throw new Exception(
                "Primero debe registrar una membresia.");

        var tabla = new Table();
        tabla.AddColumn("ID");
        tabla.AddColumn("Plan");
        tabla.AddColumn("Precio RD$");

        foreach (var plan in planes)
        {
            tabla.AddRow(
                plan.Id.ToString(),
                Markup.Escape(plan.NombrePlan),
                plan.Precio.ToString("N2"));
        }

        AnsiConsole.Write(tabla);

        return new Miembro
        {
            Nombre = AnsiConsole.Ask<string>("Nombre:"),
            Apellido = AnsiConsole.Ask<string>("Apellido:"),
            Telefono = AnsiConsole.Ask<string>("Telefono:"),
            Correo = AnsiConsole.Ask<string>("Correo:"),
            FechaRegistro = AnsiConsole.Ask<DateTime>(
                "Fecha de registro:", DateTime.Today),
            MembresiaId = AnsiConsole.Ask<int>(
                "ID de la membresia:")
        };
    }

    private void Listar()
    {
        var tabla = new Table();

        tabla.AddColumn("ID");
        tabla.AddColumn("Nombre");
        tabla.AddColumn("Apellido");
        tabla.AddColumn("Telefono");
        tabla.AddColumn("Correo");
        tabla.AddColumn("Fecha");
        tabla.AddColumn("Plan ID");

        foreach (var m in _service.Listar())
        {
            tabla.AddRow(
                m.Id.ToString(),
                Markup.Escape(m.Nombre),
                Markup.Escape(m.Apellido),
                Markup.Escape(m.Telefono),
                Markup.Escape(m.Correo),
                m.FechaRegistro.ToString("dd/MM/yyyy"),
                m.MembresiaId.ToString());
        }

        AnsiConsole.Write(tabla);
    }
}