using System.ComponentModel.DataAnnotations;

namespace ProjetoBenner.Models
{
    public class TabPreco
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo Nome obrigatório")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateOnly DtCadTabPreco { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required(ErrorMessage = "Campo Data Inicial obrigatório")]
        public DateOnly DtIni { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required(ErrorMessage = "Campo Data Final obrigatório")]
        public DateOnly DtFim { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required(ErrorMessage = "Campo Valor da hora Inicial  obrigatório")]
        [Range(1, double.MaxValue, ErrorMessage = "O valor deve ser maior que 0.")]
        public double VHIni { get; set; }

        public Boolean Active { get; set; } = true;
    }
}
