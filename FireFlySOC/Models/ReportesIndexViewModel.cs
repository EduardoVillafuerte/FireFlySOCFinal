using Microsoft.AspNetCore.Mvc.Rendering;

namespace FireFlySOC.Models
{
    public class ReportesIndexViewModel
    {
        public int TotalEmpresas { get; set; }
        public int TotalActivos { get; set; }
        public int TotalRiesgos { get; set; }
        public int TotalControles { get; set; }

        public List<SelectListItem> EmpresasDisponibles { get; set; } = new List<SelectListItem>();
    }
}
