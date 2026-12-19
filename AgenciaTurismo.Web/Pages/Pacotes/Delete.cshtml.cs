using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages.Pacotes
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;
        private readonly LogService _logService;

        public DeleteModel(AgenciaTurismoContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (pacote == null)
            {
                return NotFound();
            }

            PacoteTuristico = pacote;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacote = await _context.PacotesTuristicos.FindAsync(id);
            if (pacote != null && !pacote.IsDeleted)
            {
                // Ex12 — exclusão lógica
                pacote.IsDeleted = true;
                pacote.DeletedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                _logService.Log($"Pacote '{pacote.Titulo}' excluído logicamente.");
            }

            return RedirectToPage("./Index");
        }
    }
}
