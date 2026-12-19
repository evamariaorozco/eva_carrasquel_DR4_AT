using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages;

[Authorize]
public class CreatePacoteTuristicoModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreatePacoteTuristicoModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public PacoteTuristico Pacote { get; set; } = new() { DataInicio = DateTime.Today.AddDays(30) };

    [BindProperty]
    public List<int> DestinosSelecionados { get; set; } = new();

    public SelectList Cidades { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await CarregarCidadesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Pacote.DataInicio.Date <= DateTime.Today)
        {
            ModelState.AddModelError("Pacote.DataInicio", "A data de início deve ser futura.");
        }

        if (DestinosSelecionados.Count == 0)
        {
            ModelState.AddModelError(nameof(DestinosSelecionados), "Escolha pelo menos um destino.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarCidadesAsync();
            return Page();
        }

        Pacote.Destinos = await _context.CidadesDestino
            .Where(c => DestinosSelecionados.Contains(c.Id))
            .ToListAsync();

        _context.PacotesTuristicos.Add(Pacote);
        await _context.SaveChangesAsync();

        return RedirectToPage("/PacoteTuristicoDetails", new { id = Pacote.Id });
    }

    private async Task CarregarCidadesAsync()
    {
        var cidades = await _context.CidadesDestino
            .Include(c => c.PaisDestino)
            .OrderBy(c => c.Nome)
            .Select(c => new { c.Id, Nome = c.Nome + " (" + c.PaisDestino!.Nome + ")" })
            .ToListAsync();

        Cidades = new SelectList(cidades, "Id", "Nome");
    }
}