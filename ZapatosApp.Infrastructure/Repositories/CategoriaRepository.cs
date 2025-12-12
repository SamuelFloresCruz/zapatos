using Microsoft.EntityFrameworkCore;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;
using ZapatosApp.Infrastructure.Data;

namespace ZapatosApp.Infrastructure.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(ZapatosContext context) : base(context)
    {
    }

    public async Task<Categoria?> GetCategoriaConZapatosAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Zapatos)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}