using MascrisGymManager.Models;
using MascrisGymManager.Services;
using Spectre.Console;

namespace MascrisGymManager.Screens;

public class MembresiaScreen
{
    private readonly MembresiaService _service;

    public MembresiaScreen(MembresiaService service)
    {
        _service = service;
    }

    public void Mostrar()
    {
        while (true)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[cyan]GESTION DE MEMBRESIAS[/]"));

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
                        AnsiConsole.MarkupLine("[green]Membresia registrada.[/]");
                        break;

                    case "Listar":
                        Listar();
                        break;

                    case "Actualizar":
                        Listar();
                        int id = AnsiConsole.Ask<int>("ID a actualizar:");
                        var membresia = CapturarDatos();
                        membresia.Id = id;

                        AnsiConsole.WriteLine(
                            _service.Actualizar(membresia)
                            ? "Membresia actualizada."
                            : "Membresia no encontrada.");
                        break;

                    case "Eliminar":
                        Listar();
                        int eliminar = AnsiConsole.Ask<int>("ID a eliminar:");

                        if (AnsiConsole.Confirm("Confirma la eliminacion?"))
                        {
                            AnsiConsole.WriteLine(
                                _service.Eliminar(eliminar)
                                ? "Membresia eliminada."
                                : "Membresia no encontrada.");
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

            AnsiConsole.WriteLine("Presione Enter para continuar...");
            Console.ReadLine();
        }
    }

    private Membresia CapturarDatos()
    {
        return new Membresia
        {
            NombrePlan = AnsiConsole.Ask<string>("Nombre del plan:"),
            Precio = AnsiConsole.Ask<decimal>("Precio RD$:"),
            DuracionDias = AnsiConsole.Ask<int>("Duracion en dias:"),
            Descripcion = AnsiConsole.Ask<string>("Descripcion:")
        };
    }

    private void Listar()
    {
        var tabla = new Table();

        tabla.AddColumn("ID");
        tabla.AddColumn("Plan");
        tabla.AddColumn("Precio RD$");
        tabla.AddColumn("Dias");
        tabla.AddColumn("Descripcion");

        foreach (var m in _service.Listar())
        {
            tabla.AddRow(
                m.Id.ToString(),
                Markup.Escape(m.NombrePlan),
                m.Precio.ToString("N2"),
                m.DuracionDias.ToString(),
                Markup.Escape(m.Descripcion));
        }

        AnsiConsole.Write(tabla);
    }
}