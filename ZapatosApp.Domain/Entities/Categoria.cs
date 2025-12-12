namespace ZapatosApp.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    
    // Navigation property
    public ICollection<Zapato> Zapatos { get; set; } = new List<Zapato>();
}