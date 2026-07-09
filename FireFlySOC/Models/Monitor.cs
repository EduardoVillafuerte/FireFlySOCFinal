namespace FireFlySOC.Models
{
    public class MonitorViewModel
    {
        public int ControlesActivos { get; set; }
        public int EnRevision { get; set; }
        public int Vencidos { get; set; }
        public int EfectividadGlobal { get; set; }

        public string FrecuenciaMonitoreo { get; set; } = string.Empty;
        public string ResponsableMonitoreo { get; set; } = string.Empty;
        public int UmbralAceptacion { get; set; }
        public int RiesgosSobreUmbral { get; set; }

        public List<MonitorRiskItem> RiesgosCriticos { get; set; } = new();
        public List<MonitorControlItem> SeguimientoControles { get; set; } = new();
    }

    public class MonitorRiskItem
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Detalle { get; set; } = string.Empty;
        public string EtiquetaValor { get; set; } = string.Empty; 
        public string EstadoCss { get; set; } = string.Empty; 
        public string EtiquetaCss { get; set; } = string.Empty; x
    }

    public class MonitorControlItem
    {
        public string CodigoISO { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Detalle { get; set; } = string.Empty;
        public int Progreso { get; set; } 
        public string EstadoCss { get; set; } = string.Empty; // critical, warning, ok
    }
}
