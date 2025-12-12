using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;

namespace ZapatosApp.Web.Pages.Zapatos;

public class EditModel : PageModel
{
    private readonly IZapatoRepository _zapatoRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public EditModel(IZapatoRepository zapatoRepository, ICategoriaRepository categoriaRepository)
    {
        _zapatoRepository = zapatoRepository;
        _categoriaRepository = categoriaRepository;
    }

    [BindProperty]
    public Zapato Zapato { get; set; } = null!;

    public SelectList Categorias { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var zapato = await _zapatoRepository.GetByIdAsync(id);

        if (zapato == null)
        {
            return NotFound();
        }

        Zapato = zapato;
        var categorias = await _categoriaRepository.GetAllAsync();
        Categorias = new SelectList(categorias, "Id", "Nombre");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            var categorias = await _categoriaRepository.GetAllAsync();
            Categorias = new SelectList(categorias, "Id", "Nombre");
            return Page();
        }

        await _zapatoRepository.UpdateAsync(Zapato);
        await _zapatoRepository.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}