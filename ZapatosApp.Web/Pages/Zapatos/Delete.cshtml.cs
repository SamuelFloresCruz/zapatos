using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;

namespace ZapatosApp.Web.Pages.Zapatos;

public class DeleteModel : PageModel
{
    private readonly IZapatoRepository _zapatoRepository;

    public DeleteModel(IZapatoRepository zapatoRepository)
    {
        _zapatoRepository = zapatoRepository;
    }

    [BindProperty]
    public Zapato Zapato { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var zapato = await _zapatoRepository.GetByIdAsync(id);

        if (zapato == null)
        {
            return NotFound();
        }

        Zapato = zapato;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _zapatoRepository.DeleteAsync(Zapato.Id);
        await _zapatoRepository.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}