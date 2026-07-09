using FireFlySOC.Models;
using FireFlySOC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class ResidualController : Controller
    {
        private readonly AppDbContext _context;

        public ResidualController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Cálculo de Riesgo Residual";

            var riesgos = await _context.Risks.ToListAsync();
            var controles = await _context.Controls.ToListAsync();
            var activos = await _context.Assets.ToListAsync();

            var config = await _context.SystemSettings.FirstOrDefaultAsync();
            int umbral = config?.UmbralAceptacion ?? 4;

            var detalles = new List<ResidualRiskItem>();

            foreach (var riesgo in riesgos)
            {
                var controlesDelRiesgo = controles.Where(c => c.RiesgoId == riesgo.Id).ToList();
                int inherente = riesgo.NivelRiesgoCalculado;
                int residual = ResidualCalculator.Calcular(inherente, controlesDelRiesgo);

                detalles.Add(new ResidualRiskItem
                {
                    Id = riesgo.Id,
                    Nombre = activos.FirstOrDefault(a => a.Id == riesgo.AssetId)?.Nombre ?? "Riesgo no encontrado",
                    RiesgoInherente = inherente,
                    RiesgoResidual = residual,
                    Meta = umbral
                });
            }

            var snapshots = await _context.ResidualSnapshots
                .OrderBy(s => s.Fecha)
                .ToListAsync();

            var historial = snapshots
                .GroupBy(s => s.RiskId)
                .Select(g => new ResidualHistoryGroup
                {
                    RiskId = g.Key,
                    Nombre = activos.FirstOrDefault(a => a.Id ==
                        (riesgos.FirstOrDefault(r => r.Id == g.Key) != null ? riesgos.First(r => r.Id == g.Key).AssetId : null))?.Nombre ?? g.Key,
                    Puntos = g.Select(s => new ResidualHistoryPoint
                    {
                        Fecha = s.Fecha,
                        RiesgoInherente = s.RiesgoInherente,
                        RiesgoResidual = s.RiesgoResidual,
                        Motivo = s.Motivo
                    }).ToList()
                })
                .OrderByDescending(h => h.TieneEvolucion)
                .ThenByDescending(h => h.Puntos.Max(p => p.Fecha))
                .ToList();

            var viewModel = new ResidualViewModel
            {
                TotalRiesgos = detalles.Count,
                RiesgosBajoUmbral = detalles.Count(d => d.RiesgoResidual <= umbral),
                PromedioResidual = detalles.Any() ? Math.Round(detalles.Average(d => d.RiesgoResidual), 1) : 0,
                EfectividadGlobal = controles.Any() ? (int)Math.Round((double)controles.Count(c => c.Estado == "Implementado") / controles.Count * 100) : 0,
                Detalles = detalles,
                Historial = historial
            };

            return View(viewModel);
        }
    }
}