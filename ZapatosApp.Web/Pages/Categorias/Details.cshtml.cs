using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;

namespace ZapatosApp.Web.Pages.Categorias;

public class DetailsModel : PageModel
{
    private readonly ICategoriaRepository _categoriaRepository;

    public DetailsModel(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public Categoria Categoria { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var categoria = await _categoriaRepository.GetCategoriaConZapatosAsync(id);

        if (categoria == null)
        {
            return NotFound();
        }

        Categoria = categoria;
        return Page();
    }
}