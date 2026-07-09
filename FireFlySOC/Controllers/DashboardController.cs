using FireFlySOC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Dashboard General (ISO/IEC 27005)";

            var activos = await _context.Assets.ToListAsync();
            var riesgos = await _context.Risks.ToListAsync();
            var controles = await _context.Controls.ToListAsync();
            var observaciones = await _context.Observations.OrderByDescending(o => o.Fecha).Take(5).ToListAsync();

            double sumaResidual = 0;
            var detalleResidualPorRiesgo = new List<(Risk Riesgo, int Inherente, int Residual)>();
            if (riesgos.Any())
            {
                foreach (var r in riesgos)
                {
                    double factor = 1.0;
                    var ctrls = controles.Where(c => c.RiesgoId == r.Id);
                    foreach (var c in ctrls)
                    {
                        if (c.Estado == "Implementado") factor *= 0.5;
                        else if (c.Estado == "En curso") factor *= 0.8;
                    }
                    int residual = (int)Math.Round(r.NivelRiesgoCalculado * factor);
                    sumaResidual += residual;
                    detalleResidualPorRiesgo.Add((r, r.NivelRiesgoCalculado, residual));
                }
            }

            var riesgosCriticosSinTratar = riesgos.Where(r => r.NivelRiesgoCalculado >= 20 && r.Estado == "Sin tratar").ToList();
            var todosRiesgosCriticos = riesgos.Where(r => r.NivelRiesgoCalculado >= 20).OrderByDescending(r => r.NivelRiesgoCalculado).ToList();
            var controlesActivos = controles.Where(c => c.Estado == "Implementado" || c.Estado == "En curso").ToList();

            string NombreActivo(string assetId) => activos.FirstOrDefault(a => a.Id == assetId)?.Nombre ?? "Activo no encontrado";

            var model = new DashboardViewModel
            {
                RiesgosCriticosSinTratamiento = riesgosCriticosSinTratar.Count,
                DetalleRiesgosCriticos = riesgosCriticosSinTratar.Select(r => new RiesgoCriticoResumen
                {
                    Id = r.Id,
                    ActivoNombre = activos.FirstOrDefault(a => a.Id == r.AssetId)?.Nombre ?? "Activo no encontrado",
                    TipoAmenaza = r.TipoAmenaza
                }).ToList(),
                UltimaActualizacion = DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                TotalRiesgosCriticos = riesgos.Count(r => r.NivelRiesgoCalculado >= 20),
                TotalActivos = activos.Count,
                TotalControlesActivos = controles.Count(c => c.Estado == "Implementado" || c.Estado == "En curso"),
                ControlesPendientesResumen = controles.Where(c => c.Estado == "Pendiente")
                    .Select(c => $"{c.CodigoISO} — {c.Nombre}").ToList(),
                RiesgoResidualPromedio = riesgos.Any() ? Math.Round(sumaResidual / riesgos.Count, 1) : 0,

                ActivosInfo = activos.Count(a => a.Tipo == "Información" || a.Tipo == "Servicio"),
                ActivosTec = activos.Count(a => a.Tipo == "Tecnológico"),
                ActivosHum = activos.Count(a => a.Tipo == "Humano"),
                ActivosFis = activos.Count(a => a.Tipo == "Físico"),

                PromedioC = activos.Any() ? activos.Average(a => a.Confidencialidad) : 0,
                PromedioI = activos.Any() ? activos.Average(a => a.Integridad) : 0,
                PromedioD = activos.Any() ? activos.Average(a => a.Disponibilidad) : 0,

                ActividadesRecientes = observaciones.Select(o => new ActividadReciente
                {
                    Gravedad = o.Tipo == "Alerta" ? "critical" : "ok",
                    Fecha = o.Fecha.ToString("dd/MM HH:mm"),
                    Mensaje = $"<strong>{o.Tipo}:</strong> {o.Contenido}"
                }).ToList(),

                PreviewRiesgosCriticos = todosRiesgosCriticos.Take(5).Select(r => new MetricPreviewItem
                {
                    Titulo = $"{r.Id} — {NombreActivo(r.AssetId)}",
                    Subtitulo = $"{r.TipoAmenaza} · Nivel {r.NivelRiesgoCalculado}"
                }).ToList(),

                PreviewActivos = new List<MetricPreviewItem>
                {
                    new() { Titulo = "Información/Servicio", Subtitulo = activos.Count(a => a.Tipo == "Información" || a.Tipo == "Servicio").ToString() },
                    new() { Titulo = "Tecnológicos", Subtitulo = activos.Count(a => a.Tipo == "Tecnológico").ToString() },
                    new() { Titulo = "Humanos", Subtitulo = activos.Count(a => a.Tipo == "Humano").ToString() },
                    new() { Titulo = "Físicos", Subtitulo = activos.Count(a => a.Tipo == "Físico").ToString() },
                },

                PreviewControlesActivos = controlesActivos.Take(5).Select(c => new MetricPreviewItem
                {
                    Titulo = $"{c.CodigoISO} — {c.Nombre}",
                    Subtitulo = c.Estado
                }).ToList(),

                PreviewResidual = detalleResidualPorRiesgo
                    .OrderByDescending(x => x.Residual)
                    .Take(5)
                    .Select(x => new MetricPreviewItem
                    {
                        Titulo = $"{x.Riesgo.Id} — {NombreActivo(x.Riesgo.AssetId)}",
                        Subtitulo = $"Inherente {x.Inherente} → Residual {x.Residual}"
                    }).ToList()
            };

            ViewBag.RiesgosMatriz = riesgos.Select(r => new RiskItem
            {
                Nombre = r.Vulnerabilidad,
                Probabilidad = r.Probabilidad,
                Impacto = r.Impacto,
                Color = r.NivelRiesgoCalculado >= 20 ? "#EF4444"
                      : r.NivelRiesgoCalculado >= 10 ? "#F97316"
                      : r.NivelRiesgoCalculado >= 5 ? "#F59E0B"
                      : "#22C55E"
            }).ToList();

            return View(model);

        }
    }
}