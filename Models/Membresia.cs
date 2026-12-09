namespace MascrisGymManager.Models;

public class Membresia
{
    public int Id { get; set; }
    public string NombrePlan { get; set; } = "";
    public decimal Precio { get; set; }
    public int DuracionDias { get; set; }
    public string Descripcion { get; set; } = "";
}