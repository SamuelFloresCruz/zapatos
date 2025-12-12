using ZapatosApp.Domain.Entities;

namespace ZapatosApp.Domain.Interfaces;

public interface IZapatoRepository : IRepository<Zapato>
{
    Task<IEnumerable<Zapato>> GetZapatosByCategoriaAsync(int categoriaId);
    Task<IEnumerable<Zapato>> GetZapatosConCategoriaAsync();
}