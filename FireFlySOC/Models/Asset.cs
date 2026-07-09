using System.ComponentModel.DataAnnotations;

namespace FireFlySOC.Models
{
    public class Asset
    {
        [Key]
        public string Id { get; set; } = string.Empty; 

        [Required(ErrorMessage = "El nombre del activo es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar una categoría.")]
        public string Tipo { get; set; } = string.Empty; 

        [Required(ErrorMessage = "Debe seleccionar la empresa/organización dueña del activo.")]
        [Display(Name = "Empresa")]
        public string EmpresaId { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string EmpresaNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El propietario o área responsable es obligatorio.")]
        [StringLength(100)]
        [Display(Name = "Propietario (dueño del activo)")]
        public string Propietario { get; set; } = string.Empty; 

        [Required(ErrorMessage = "El responsable operativo del activo es obligatorio.")]
        [StringLength(100)]
        [Display(Name = "Responsable (custodio operativo)")]
        public string Responsable { get; set; } = string.Empty; 

        [Range(1, 5, ErrorMessage = "La Confidencialidad debe estar entre 1 y 5.")]
        public int Confidencialidad { get; set; } = 3;

        [Range(1, 5, ErrorMessage = "La Integridad debe estar entre 1 y 5.")]
        public int Integridad { get; set; } = 3;

        [Range(1, 5, ErrorMessage = "La Disponibilidad debe estar entre 1 y 5.")]
        public int Disponibilidad { get; set; } = 3;

        public int ValorCia => Confidencialidad + Integridad + Disponibilidad;

        public string Criticidad
        {
            get
            {
                if (ValorCia >= 13) return "Crítico";
                if (ValorCia >= 10) return "Alto";
                if (ValorCia >= 6) return "Medio";
                return "Bajo";
            }
        }
    }
}
