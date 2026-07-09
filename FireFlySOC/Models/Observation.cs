using System.ComponentModel.DataAnnotations;

namespace FireFlySOC.Models
{
    public class Observation
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe especificar el destinatario.")]
        public string DirigidoA { get; set; } = string.Empty;

        [Required]
        public string Tipo { get; set; } = string.Empty; 

        [Required(ErrorMessage = "El contenido no puede estar vacío.")]
        public string Contenido { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string EstadoCss => Tipo switch
        {
            "Alerta" => "warning",
            "Recomendación" => "ok",
            "Observación" => "ok",
            _ => "ok"
        };
    }

    public class CommsViewModel
    {
        public Observation NuevaObservacion { get; set; } = new();
        public List<Observation> HistorialReciente { get; set; } = new();
    }


}