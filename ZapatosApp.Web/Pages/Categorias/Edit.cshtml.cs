using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;

namespace ZapatosApp.Web.Pages.Categorias;

public class EditModel : PageModel
{
    private readonly ICategoriaRepository _categoriaRepository;

    public EditModel(ICategoriaRepository categoriaRepository)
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
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _categoriaRepository.UpdateAsync(Categoria);
        await _categoriaRepository.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}