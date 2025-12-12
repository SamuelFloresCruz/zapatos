namespace ZapatosApp.Domain.Entities;

public class Zapato
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string Talla { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int Stock { get; set; }
    public string? Descripcion { get; set; }
    public int CategoriaId { get; set; }
    
    // Navigation property
    public Categoria? Categoria { get; set; }
}