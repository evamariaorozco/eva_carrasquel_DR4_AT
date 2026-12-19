using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models;

public class PaisDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do país.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 80 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    public List<CidadeDestino> Cidades { get; set; } = new();
}