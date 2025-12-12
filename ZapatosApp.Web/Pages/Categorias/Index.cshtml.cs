using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;

namespace ZapatosApp.Web.Pages.Categorias;

public class IndexModel : PageModel
{
    private readonly ICategoriaRepository _categoriaRepository;

    public IndexModel(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public IEnumerable<Categoria> Categorias { get; set; } = new List<Categoria>();

    public async Task OnGetAsync()
    {
        Categorias = await _categoriaRepository.GetAllAsync();
    }
}