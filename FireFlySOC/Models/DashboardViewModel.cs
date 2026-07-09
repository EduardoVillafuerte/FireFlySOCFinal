namespace FireFlySOC.Models
{
    public class DashboardViewModel
    {
        public int RiesgosCriticosSinTratamiento { get; set; }
        public string UltimaActualizacion { get; set; } = string.Empty;

        public List<RiesgoCriticoResumen> DetalleRiesgosCriticos { get; set; } = new();

        public int TotalRiesgosCriticos { get; set; }
        public int TotalActivos { get; set; }
        public int TotalControlesActivos { get; set; }
        public double RiesgoResidualPromedio { get; set; }

        public List<string> ControlesPendientesResumen { get; set; } = new();

        public int ActivosInfo { get; set; }
        public int ActivosTec { get; set; }
        public int ActivosHum { get; set; }
        public int ActivosFis { get; set; }

        public double PromedioC { get; set; }
        public double PromedioI { get; set; }
        public double PromedioD { get; set; }

        public List<ActividadReciente> ActividadesRecientes { get; set; } = new();

        public List<MetricPreviewItem> PreviewRiesgosCriticos { get; set; } = new();
        public List<MetricPreviewItem> PreviewActivos { get; set; } = new();
        public List<MetricPreviewItem> PreviewControlesActivos { get; set; } = new();
        public List<MetricPreviewItem> PreviewResidual { get; set; } = new();
    }

    public class MetricPreviewItem
    {
        public string Titulo { get; set; } = string.Empty;
        public string Subtitulo { get; set; } = string.Empty;
    }

    public class ActividadReciente
    {
        public string Gravedad { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
    }

    public class RiesgoCriticoResumen
    {
        public string Id { get; set; } = string.Empty;
        public string ActivoNombre { get; set; } = string.Empty;
        public string TipoAmenaza { get; set; } = string.Empty;
    }
}