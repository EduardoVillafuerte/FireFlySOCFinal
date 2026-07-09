using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FireFlySOC.Models
{
    public class Risk
    {
        [Key]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un activo.")]
        public string AssetId { get; set; } = string.Empty;

        public string AssetNombre { get; set; } = string.Empty;

        [Required]
        public string TipoAmenaza { get; set; } = string.Empty;

        [Required]
        public string Vulnerabilidad { get; set; } = string.Empty;


        [Required(ErrorMessage = "Debe describir el riesgo (la consecuencia si la amenaza explota esta vulnerabilidad).")]
        [Display(Name = "Riesgo (qué podría pasar)")]
        public string DescripcionRiesgo { get; set; } = string.Empty;

 
        [RegularExpression(@"^CVE-\d{4}-\d{4,7}$",
            ErrorMessage = "El formato debe ser CVE-AAAA-NNNN (ej. CVE-2024-3400).")]
        [Display(Name = "CVE (si aplica)")]
        public string? Cve { get; set; }

        public string ControlesExistentes { get; set; } = string.Empty;


        [Range(1, 5)]
        [Display(Name = "Probabilidad (según la Amenaza)")]
        public int Probabilidad { get; set; } = 3;

        [Range(1, 5)]
        [Display(Name = "Impacto (según severidad de la Vulnerabilidad)")]
        public int Impacto { get; set; } = 4;

        public string Estado { get; set; } = "Sin tratar"; 

        public int NivelRiesgoCalculado => Probabilidad * Impacto;

        public string Criticidad
        {
            get
            {
                if (NivelRiesgoCalculado >= 20) return "Crítico"; 
                if (NivelRiesgoCalculado >= 10) return "Alto";    
                if (NivelRiesgoCalculado >= 5) return "Medio";    
                return "Bajo";                                    
            }
        }
    }

    public class RiskIndexViewModel
    {
        public int TotalCriticos { get; set; }
        public int TotalAltos { get; set; }
        public int TotalMedios { get; set; }

        public Risk NuevoRiesgo { get; set; } = new Risk();
        public List<SelectListItem> ActivosDisponibles { get; set; } = new List<SelectListItem>();

        public List<Risk> Riesgos { get; set; } = new List<Risk>();
    }
}