using System.ComponentModel.DataAnnotations;

namespace FireFlySOC.Models
{
    public class Empresa
    {
        [Key]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El sector/rubro es obligatorio.")]
        [StringLength(100)]
        public string Sector { get; set; } = string.Empty; 

        [Required(ErrorMessage = "El responsable de la cuenta/contrato es obligatorio.")]
        [StringLength(100)]
        [Display(Name = "Responsable de la relación")]
        public string ResponsableCuenta { get; set; } = string.Empty; 
    }
}
