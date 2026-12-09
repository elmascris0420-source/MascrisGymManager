namespace MascrisGymManager.Models;

public class Miembro
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Correo { get; set; } = "";
    public DateTime FechaRegistro { get; set; }
    public int MembresiaId { get; set; }
}