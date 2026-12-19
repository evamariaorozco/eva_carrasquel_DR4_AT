using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages;

public class PacoteTuristicoDetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public PacoteTuristicoDetailsModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public PacoteTuristico Pacote { get; set; } = default!;
    public int VagasRestantes { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Destinos).ThenInclude(c => c.PaisDestino)
            .Include(p => p.Reservas).ThenInclude(r => r.Cliente)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

        if (pacote == null)
        {
            return NotFound();
        }

        Pacote = pacote;
        VagasRestantes = pacote.CapacidadeMaxima - pacote.Reservas.Count;
        return Page();
    }
}