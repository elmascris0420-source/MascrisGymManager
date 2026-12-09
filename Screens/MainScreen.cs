using Spectre.Console;

namespace MascrisGymManager.Screens;

public class MainScreen
{
    private readonly MiembroScreen _miembros;
    private readonly MembresiaScreen _membresias;

    public MainScreen(
        MiembroScreen miembros,
        MembresiaScreen membresias)
    {
        _miembros = miembros;
        _membresias = membresias;
    }

    public void Mostrar()
    {
        while (true)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new FigletText("MASCRIS GYM")
                    .Centered()
                    .Color(Color.Cyan));

            AnsiConsole.MarkupLine(
                "[green]Base de datos conectada.[/]");

            AnsiConsole.Write(
                new Rule("[yellow]MENU PRINCIPAL[/]"));

            var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Seleccione una opcion:")
                    .AddChoices(
                        "Gestionar miembros",
                        "Gestionar membresias",
                        "Salir"));

            switch (opcion)
            {
                case "Gestionar miembros":
                    _miembros.Mostrar();
                    break;

                case "Gestionar membresias":
                    _membresias.Mostrar();
                    break;

                case "Salir":
                    AnsiConsole.MarkupLine(
                        "[cyan]Gracias por utilizar MASCRIS GYM.[/]");
                    return;
            }
        }
    }
}