using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models;

public class CidadeDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da cidade.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 80 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "País")]
    public int PaisDestinoId { get; set; }
    public PaisDestino? PaisDestino { get; set; }

    public List<PacoteTuristico> Pacotes { get; set; } = new();
}