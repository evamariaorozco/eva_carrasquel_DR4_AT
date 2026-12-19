using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;

namespace AgenciaTurismo.Web.Pages.Pacotes
{
    public class DetailsModel : PageModel
    {
        private readonly AgenciaTurismo.Web.Data.AgenciaTurismoContext _context;

        public DetailsModel(AgenciaTurismo.Web.Data.AgenciaTurismoContext context)
        {
            _context = context;
        }

        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos.FirstOrDefaultAsync(m => m.Id == id);

            if (pacoteturistico is not null)
            {
                PacoteTuristico = pacoteturistico;

                return Page();
            }

            return NotFound();
        }
    }
}
