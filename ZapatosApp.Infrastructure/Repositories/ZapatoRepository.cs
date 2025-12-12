using Microsoft.EntityFrameworkCore;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;
using ZapatosApp.Infrastructure.Data;

namespace ZapatosApp.Infrastructure.Repositories;

public class ZapatoRepository : Repository<Zapato>, IZapatoRepository
{
    public ZapatoRepository(ZapatosContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Zapato>> GetZapatosByCategoriaAsync(int categoriaId)
    {
        return await _dbSet
            .Include(z => z.Categoria)
            .Where(z => z.CategoriaId == categoriaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Zapato>> GetZapatosConCategoriaAsync()
    {
        return await _dbSet
            .Include(z => z.Categoria)
            .ToListAsync();
    }

    public override async Task<Zapato?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(z => z.Categoria)
            .FirstOrDefaultAsync(z => z.Id == id);
    }
}