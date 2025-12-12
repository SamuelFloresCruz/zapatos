using ZapatosApp.Domain.Entities;

namespace ZapatosApp.Domain.Interfaces;

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<Categoria?> GetCategoriaConZapatosAsync(int id);
}