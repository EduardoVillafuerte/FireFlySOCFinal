namespace FireFlySOC.Models
{
    public class ResidualViewModel
    {
        public double PromedioResidual { get; set; }
        public int RiesgosBajoUmbral { get; set; }
        public int TotalRiesgos { get; set; }
        public int EfectividadGlobal { get; set; }

        public List<ResidualRiskItem> Detalles { get; set; } = new();

        public List<ResidualHistoryGroup> Historial { get; set; } = new();
    }

    public class ResidualHistoryGroup
    {
        public string RiskId { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty; 

        public List<ResidualHistoryPoint> Puntos { get; set; } = new();

        public int NivelInicial => Puntos.Count > 0 ? Puntos[0].RiesgoResidual : 0;
        public int NivelActual => Puntos.Count > 0 ? Puntos[^1].RiesgoResidual : 0;

        public int PorcentajeReduccionTotal => NivelInicial == 0 ? 0 :
            (int)Math.Round((double)(NivelInicial - NivelActual) / NivelInicial * 100);

        public bool TieneEvolucion => Puntos.Count > 1 && NivelActual != NivelInicial;
    }

    public class ResidualHistoryPoint
    {
        public DateTime Fecha { get; set; }
        public int RiesgoInherente { get; set; }
        public int RiesgoResidual { get; set; }
        public string Motivo { get; set; } = string.Empty;

        private static string Clasificar(int nivel) => nivel switch
        {
            >= 20 => "Crítico",
            >= 10 => "Alto",
            >= 5 => "Medio",
            _ => "Bajo"
        };

        public string NivelTexto => Clasificar(RiesgoResidual);
    }

    public class ResidualRiskItem
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int RiesgoInherente { get; set; }
        public int RiesgoResidual { get; set; }
        public int Meta { get; set; }

        public int PorcentajeReduccion => RiesgoInherente == 0 ? 0 :
            (int)Math.Round((double)(RiesgoInherente - RiesgoResidual) / RiesgoInherente * 100);

        public bool ExcedeMeta => RiesgoResidual > Meta;

        private static string Clasificar(int nivel) => nivel switch
        {
            >= 20 => "Crítico",
            >= 10 => "Alto",
            >= 5 => "Medio",
            _ => "Bajo"
        };

        public string NivelInherenteTexto => Clasificar(RiesgoInherente);
        public string NivelResidualTexto => Clasificar(RiesgoResidual);
        public bool CambioDeNivel => NivelInherenteTexto != NivelResidualTexto;
    }
}
