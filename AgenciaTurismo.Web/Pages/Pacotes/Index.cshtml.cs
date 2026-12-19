using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages.Pacotes
{
    public class IndexModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public IndexModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public IList<PacoteTuristico> PacoteTuristico { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Ex11 — personalização da consulta
            PacoteTuristico = await _context.PacotesTuristicos
                .Where(p => !p.IsDeleted)
                .Include(p => p.Destinos).ThenInclude(c => c.PaisDestino)
                .Include(p => p.Reservas)
                .OrderBy(p => p.DataInicio)
                .ToListAsync();
        }
    }
}
