using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

public class ViewNotesModel : PageModel
{
    private readonly string _pasta;

    public ViewNotesModel(IWebHostEnvironment env)
    {
        // wwwroot/files
        _pasta = Path.Combine(env.WebRootPath, "files");
        Directory.CreateDirectory(_pasta);
    }

    [BindProperty]
    [Required(ErrorMessage = "Dê um título para a nota.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 50 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Escreva o conteúdo da nota.")]
    [Display(Name = "Conteúdo")]
    public string Conteudo { get; set; } = string.Empty;

    public List<string> Arquivos { get; set; } = new();
    public string? ArquivoSelecionado { get; set; }
    public string? ConteudoSelecionado { get; set; }

    // GET /ViewNotes?arquivo=nome.txt
    public void OnGet(string? arquivo)
    {
        CarregarArquivos();

        if (!string.IsNullOrEmpty(arquivo))
        {
            // Path.GetFileName descarta pastas (impede ler fora de wwwroot/files)
            var nome = Path.GetFileName(arquivo);
            var caminho = Path.Combine(_pasta, nome);

            if (nome.EndsWith(".txt") && System.IO.File.Exists(caminho))
            {
                ArquivoSelecionado = nome;
                ConteudoSelecionado = System.IO.File.ReadAllText(caminho);
            }
        }
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            CarregarArquivos();
            return Page();
        }

        // Nome de arquivo seguro: só letras, números, - e _
        var nomeSeguro = Regex.Replace(Titulo.Trim(), @"[^a-zA-Z0-9_-]", "_");
        var nome = $"{DateTime.Now:yyyyMMdd_HHmmss}_{nomeSeguro}.txt";

        System.IO.File.WriteAllText(Path.Combine(_pasta, nome), Conteudo);

        return RedirectToPage(new { arquivo = nome });
    }

    private void CarregarArquivos()
    {
        Arquivos = Directory.GetFiles(_pasta, "*.txt")
            .Select(Path.GetFileName)
            .OrderByDescending(n => n)
            .ToList()!;
    }
}