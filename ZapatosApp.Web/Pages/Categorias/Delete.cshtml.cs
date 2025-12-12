using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;

namespace ZapatosApp.Web.Pages.Categorias;

public class DeleteModel : PageModel
{
    private readonly ICategoriaRepository _categoriaRepository;

    public DeleteModel(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    [BindProperty]
    public Categoria Categoria { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);

        if (categoria == null)
        {
            return NotFound();
        }

        Categoria = categoria;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _categoriaRepository.DeleteAsync(Categoria.Id);
        await _categoriaRepository.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}