using System.ComponentModel.DataAnnotations;

namespace FireFlySOC.Models
{
    public class Control
    {
        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string CodigoISO { get; set; } = string.Empty; 

        [Required]
        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public string Estrategia { get; set; } = "Mitigar"; 

        public string Estado { get; set; } = "Pendiente"; 

        [Required]
        public string Responsable { get; set; } = string.Empty;

        public string RiesgoId { get; set; } = string.Empty;


        [Required(ErrorMessage = "La fecha de inicio del tratamiento es obligatoria.")]
        [Display(Name = "Fecha de inicio del tratamiento")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe indicar cuándo espera resolver el tratamiento.")]
        [Display(Name = "Fecha esperada de resolución")]
        [DataType(DataType.Date)]
        public DateTime FechaEsperadaResolucion { get; set; } = DateTime.Now.AddDays(30);

        [Required(ErrorMessage = "Debe describir el resultado esperado del tratamiento.")]
        [Display(Name = "Resultado esperado")]
        public string ResultadoEsperado { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe indicar cuándo se monitoreará el resultado esperado.")]
        [Display(Name = "Fecha de monitoreo del resultado")]
        [DataType(DataType.Date)]
        public DateTime FechaMonitoreo { get; set; } = DateTime.Now.AddDays(45);

        public bool TratamientoVencido => Estado != "Implementado" && DateTime.Now > FechaEsperadaResolucion;
    }

    public class TreatmentIndexViewModel
    {
        public int RiesgosMitigar { get; set; }
        public int RiesgosTransferir { get; set; }
        public int RiesgosAceptar { get; set; }
        public int RiesgosEvitar { get; set; }

        public List<Control> Controles { get; set; } = new List<Control>();
    }

}