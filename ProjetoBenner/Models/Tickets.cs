using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoBenner.Models
{
    public class Tickets
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo Placa obrigatório!")]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo Hora da Chegada obrigatório!")]
        public DateTime HChegada { get; set; } = DateTime.Now;
        public DateTime HSaida { get; set; } = DateTime.MinValue;

        public bool StatusPag { get; set; } = false;

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorPag { get; set; }


        [Required]
        public DateOnly DtCadTicket { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required]
        public int TabPrecoId { get; set; }
        public TabPreco? TabPreco { get; set; }
    }
}
