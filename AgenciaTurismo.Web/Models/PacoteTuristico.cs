using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models;

public class PacoteTuristico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o título do pacote.")]
    [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
    [StringLength(100, ErrorMessage = "O título pode ter no máximo 100 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Data de início")]
    public DateTime DataInicio { get; set; }

    [Range(1, 60, ErrorMessage = "O pacote deve ter entre 1 e 60 diárias.")]
    [Display(Name = "Nº de diárias")]
    public int NumeroDiarias { get; set; }

    [Range(1, 500, ErrorMessage = "A capacidade deve ficar entre 1 e 500.")]
    [Display(Name = "Capacidade máxima")]
    public int CapacidadeMaxima { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Informe um preço válido.")]
    [DataType(DataType.Currency)]
    [Display(Name = "Preço da diária")]
    public decimal Preco { get; set; }

    // Exclusão lógica (Ex12)
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public List<CidadeDestino> Destinos { get; set; } = new();
    public List<Reserva> Reservas { get; set; } = new();
}