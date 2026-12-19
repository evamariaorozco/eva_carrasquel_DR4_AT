using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Pages;

public class CalculadoraModel : PageModel
{
    [BindProperty]
    [Range(0.01, 100000, ErrorMessage = "Informe um preço válido.")]
    [Display(Name = "Preço da diária")]
    public decimal Preco { get; set; } = 100m;

    [BindProperty]
    [Range(1, 60, ErrorMessage = "Entre 1 e 60 diárias.")]
    [Display(Name = "Nº de diárias")]
    public int NumeroDiarias { get; set; } = 5;

    public decimal? PrecoComDesconto { get; set; }
    public decimal? ValorTotal { get; set; }
    public decimal? ValorTotalComDesconto { get; set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        // Ex01
        CalculateDelegate desconto = CalculosPacote.Desconto;
        PrecoComDesconto = desconto(Preco);

        // Ex03
        ValorTotal = CalculosPacote.CalcularTotal(NumeroDiarias, CalculosPacote.EmCentavos(Preco));
        ValorTotalComDesconto = CalculosPacote.CalcularTotal(NumeroDiarias, CalculosPacote.EmCentavos(PrecoComDesconto.Value));
    }
}