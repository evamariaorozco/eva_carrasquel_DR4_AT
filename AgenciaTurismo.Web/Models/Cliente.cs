using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do cliente.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(120)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    public List<Reserva> Reservas { get; set; } = new();
}