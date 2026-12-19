using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models;

// Ex04 assinatura do evento personalizado
public delegate void CapacityReachedHandler(PacoteTuristico pacote, int totalReservas);

public class Reserva
{
    // Ex04 evento disparado quando um pacote atinge a capacidade máxima
    public static event CapacityReachedHandler? CapacityReached;

    public static bool VerificarCapacidade(PacoteTuristico pacote, int totalReservas)
    {
        if (totalReservas >= pacote.CapacidadeMaxima)
        {
            CapacityReached?.Invoke(pacote, totalReservas);
            return true;
        }
        return false;
    }
    public int Id { get; set; }

    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    [Display(Name = "Pacote")]
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico? PacoteTuristico { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data da reserva")]
    public DateTime DataReserva { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Escreva uma observação.")]
    [MinLength(5, ErrorMessage = "A observação deve ter pelo menos 5 caracteres.")]
    [StringLength(300)]
    [Display(Name = "Observação")]
    public string Observacao { get; set; } = string.Empty;
}