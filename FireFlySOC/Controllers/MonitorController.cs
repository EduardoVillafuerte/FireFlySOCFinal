using FireFlySOC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class MonitorController : Controller
    {     
        private readonly AppDbContext _context;

        public MonitorController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Panel de Monitoreo y Supervisión";

            var controles = await _context.Controls.ToListAsync();
            var riesgos = await _context.Risks.ToListAsync();
            var activos = await _context.Assets.ToListAsync();
            var config = await _context.SystemSettings.FirstOrDefaultAsync();
            int umbral = config?.UmbralAceptacion ?? 4;

            var viewModel = new MonitorViewModel
            {
                ControlesActivos = controles.Count(c => c.Estado == "Implementado"),
                EnRevision = controles.Count(c => c.Estado == "En curso"),
                Vencidos = controles.Count(c => c.TratamientoVencido),
                EfectividadGlobal = controles.Any() ? (int)Math.Round((double)controles.Count(c => c.Estado == "Implementado") / controles.Count * 100) : 0,

                FrecuenciaMonitoreo = config?.FrecuenciaMonitoreo ?? "Semanal",
                ResponsableMonitoreo = config?.ResponsableMonitoreo ?? "Sin asignar",
                UmbralAceptacion = umbral,
                RiesgosSobreUmbral = riesgos.Count(r => r.NivelRiesgoCalculado > umbral),

                RiesgosCriticos = riesgos.Where(r => r.NivelRiesgoCalculado >= 10).Select(r => new MonitorRiskItem
                {
                    Id = r.Id,
                    Nombre = activos.FirstOrDefault(a => a.Id == r.AssetId)?.Nombre ?? "Desconocido",
                    Detalle = r.Vulnerabilidad,
                    EtiquetaValor = r.NivelRiesgoCalculado.ToString(),
                    EstadoCss = r.NivelRiesgoCalculado >= 20 ? "critical" : "warning",
                    EtiquetaCss = r.NivelRiesgoCalculado >= 20 ? "tag-critical" : "tag-high"
                }).ToList(),

                SeguimientoControles = controles.Select(c => new MonitorControlItem
                {
                    CodigoISO = c.CodigoISO,
                    Nombre = c.Nombre,
                    Detalle = $"Responsable: {c.Responsable}",
                    Progreso = c.Estado == "Implementado" ? 100 : (c.Estado == "En curso" ? 50 : 10),
                    EstadoCss = c.Estado == "Implementado" ? "ok" : (c.Estado == "En curso" ? "warning" : "critical")
                }).ToList()
            };

            return View(viewModel);
        }
    }
}