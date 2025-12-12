using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Domain.Entities;
using ZapatosApp.Domain.Interfaces;

namespace ZapatosApp.Web.Pages.Zapatos;

public class IndexModel : PageModel
{
    private readonly IZapatoRepository _zapatoRepository;

    public IndexModel(IZapatoRepository zapatoRepository)
    {
        _zapatoRepository = zapatoRepository;
    }

    public IEnumerable<Zapato> Zapatos { get; set; } = new List<Zapato>();

    public async Task OnGetAsync()
    {
        Zapatos = await _zapatoRepository.GetZapatosConCategoriaAsync();
    }
}