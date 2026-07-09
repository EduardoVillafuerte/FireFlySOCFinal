using System.ComponentModel.DataAnnotations;

namespace FireFlySOC.Models
{

    public class ResidualSnapshot
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string RiskId { get; set; } = string.Empty; 

        public DateTime Fecha { get; set; } = DateTime.Now;


        public int RiesgoInherente { get; set; }

        public int RiesgoResidual { get; set; }

        [Required]
        public string Motivo { get; set; } = string.Empty;
    }
}
