using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages;

public class CreateClienteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateClienteModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public List<Cliente> Clientes { get; set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    public async Task OnGetAsync()
    {
        Clientes = await _context.Clientes.OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await _context.Clientes.AnyAsync(c => c.Email == Cliente.Email))
        {
            ModelState.AddModelError("Cliente.Email", "Já existe um cliente com este e-mail.");
        }

        if (!ModelState.IsValid)
        {
            Clientes = await _context.Clientes.OrderBy(c => c.Nome).ToListAsync();
            return Page();
        }

        _context.Clientes.Add(Cliente);
        await _context.SaveChangesAsync();

        Mensagem = $"Cliente {Cliente.Nome} cadastrado.";
        return RedirectToPage();
    }
}