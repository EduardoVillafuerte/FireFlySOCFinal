namespace FireFlySOC.Models
{
    public class RiskMatrixViewModel
    {
        public List<RiskItem> Riesgos { get; set; } = new();
    }

    public class RiskItem
    {
        public string Nombre { get; set; }
        public int Probabilidad { get; set; } 
        public int Impacto { get; set; }      
        public string Color { get; set; }     
    }
}