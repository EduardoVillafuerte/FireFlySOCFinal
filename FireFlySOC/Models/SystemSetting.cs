using System.ComponentModel.DataAnnotations;

namespace FireFlySOC.Models
{
    public class SystemSetting
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [Range(1, 25)]
        public int UmbralAceptacion { get; set; } = 4;

        [Required]
        public string MetodoValoracion { get; set; } = "Probabilidad × Impacto (1–5)";

        [Required]
        public string MarcoReferencia { get; set; } = "ISO/IEC 27002:2022";

        [Required]
        [Display(Name = "Frecuencia de monitoreo")]
        public string FrecuenciaMonitoreo { get; set; } = "Semanal";

        [Required(ErrorMessage = "Debe indicar quién es responsable del monitoreo.")]
        [Display(Name = "Responsable del monitoreo")]
        public string ResponsableMonitoreo { get; set; } = string.Empty;
    }

    public class UserRoleItem
    {
        public string Iniciales { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty; 
        public string AvatarCss { get; set; } = string.Empty;
        public string RolCss { get; set; } = string.Empty;
    }

    public class SettingsViewModel
    {
        public SystemSetting Parametros { get; set; } = new SystemSetting();
        public List<UserRoleItem> Usuarios { get; set; } = new List<UserRoleItem>();
    }
}