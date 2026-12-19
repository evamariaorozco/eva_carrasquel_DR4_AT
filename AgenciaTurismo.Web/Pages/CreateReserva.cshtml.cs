using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace AgenciaTurismo.Web.Pages;

public class CreateReservaModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    private readonly LogService _logService;

    public CreateReservaModel(AgenciaTurismoContext context, LogService logService)
    {
        _context = context;
        _logService = logService;
    }

    [BindProperty]
    public Reserva Reserva { get; set; } = new();

    public SelectList Clientes { get; set; } = default!;
    public SelectList Pacotes { get; set; } = default!;
    public IReadOnlyList<string> Logs => _logService.Memoria;

    [TempData]
    public string? Mensagem { get; set; }

    [TempData]
    public string? Alerta { get; set; }

    public async Task OnGetAsync()
    {
        await CarregarListasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId && !p.IsDeleted);

        if (pacote == null)
        {
            ModelState.AddModelError("Reserva.PacoteTuristicoId", "Escolha um pacote.");
        }
        else
        {
            // Regra: só pacotes com data futura
            if (pacote.DataInicio.Date <= DateTime.Today)
            {
                ModelState.AddModelError("Reserva.PacoteTuristicoId", "Este pacote já começou ou terminou.");
            }

            // Regra: ao atingir a capacidade, novas reservas são bloqueadas
            if (pacote.Reservas.Count >= pacote.CapacidadeMaxima)
            {
                ModelState.AddModelError("Reserva.PacoteTuristicoId", "Este pacote está lotado.");
            }

            // Regra: o mesmo cliente não reserva o mesmo pacote (mesma data) duas vezes
            if (pacote.Reservas.Any(r => r.ClienteId == Reserva.ClienteId))
            {
                ModelState.AddModelError("Reserva.ClienteId", "Este cliente já tem reserva neste pacote.");
            }
        }

        if (!await _context.Clientes.AnyAsync(c => c.Id == Reserva.ClienteId))
        {
            ModelState.AddModelError("Reserva.ClienteId", "Escolha um cliente.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        Reserva.DataReserva = DateTime.Now;
        _context.Reservas.Add(Reserva);
        await _context.SaveChangesAsync();

        var cliente = await _context.Clientes.FindAsync(Reserva.ClienteId);
        var total = CalculosPacote.CalcularTotal(pacote!.NumeroDiarias, CalculosPacote.EmCentavos(pacote.Preco));

        // Ex02
        _logService.Log($"Reserva #{Reserva.Id} criada: {cliente!.Nome} no pacote '{pacote.Titulo}'.");

        Mensagem = $"Reserva criada para {cliente.Nome}. Valor total: {total.ToString("C", new CultureInfo("pt-BR"))}.";

        // Ex04
        if (Reserva.VerificarCapacidade(pacote, pacote.Reservas.Count))
        {
            Alerta = $"O pacote '{pacote.Titulo}' atingiu a capacidade máxima. Novas reservas estão bloqueadas.";
            _logService.Log($"Capacidade atingida no pacote '{pacote.Titulo}'.");
        }

        return RedirectToPage();
    }

    private async Task CarregarListasAsync()
    {
        Clientes = new SelectList(await _context.Clientes.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome");

        // Só aparecem pacotes com data futura e com vagas
        var hoje = DateTime.Today;
        var pacotes = await _context.PacotesTuristicos
            .Where(p => !p.IsDeleted && p.DataInicio > hoje && p.Reservas.Count < p.CapacidadeMaxima)
            .OrderBy(p => p.DataInicio)
            .Select(p => new { p.Id, Nome = p.Titulo + " — " + (p.CapacidadeMaxima - p.Reservas.Count) + " vagas" })
            .ToListAsync();

        Pacotes = new SelectList(pacotes, "Id", "Nome");
    }
}