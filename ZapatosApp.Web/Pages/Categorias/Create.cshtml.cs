using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;

namespace ZapatosApp.Web.Pages.Categorias;

public class CreateModel : PageModel
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CreateModel(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    [BindProperty]
    public Categoria Categoria { get; set; } = new Categoria();

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _categoriaRepository.AddAsync(Categoria);
        await _categoriaRepository.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}