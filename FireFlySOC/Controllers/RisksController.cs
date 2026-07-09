using FireFlySOC.Models;
using FireFlySOC.Models.Catalogs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class RisksController : Controller
    {
        private readonly AppDbContext _context;

        public RisksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Risks
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Identificación de Riesgos";

            var listaRiesgos = await _context.Risks.ToListAsync();

            var listaActivos = await _context.Assets.ToListAsync();

            foreach (var risk in listaRiesgos)
            {
                var activo = listaActivos.FirstOrDefault(a => a.Id == risk.AssetId);
                risk.AssetNombre = activo != null ? activo.Nombre : "Activo no encontrado";
            }

            var viewModel = new RiskIndexViewModel
            {
                Riesgos = listaRiesgos,
                TotalCriticos = listaRiesgos.Count(r => r.NivelRiesgoCalculado >= 20),
                TotalAltos = listaRiesgos.Count(r => r.NivelRiesgoCalculado >= 10 && r.NivelRiesgoCalculado < 20),
                TotalMedios = listaRiesgos.Count(r => r.NivelRiesgoCalculado >= 5 && r.NivelRiesgoCalculado < 10),

                ActivosDisponibles = listaActivos.Select(a => new SelectListItem
                {
                    Value = a.Id,
                    Text = $"{a.Id} — {a.Nombre}"
                }).ToList()
            };

            ViewBag.AmenazasMagerit = MageritCatalog.Amenazas;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RiskIndexViewModel model)
        {
            var nuevoRiesgo = model.NuevoRiesgo;

            if (ModelState.IsValid)
            {
                int cantidadActual = await _context.Risks.CountAsync();
                nuevoRiesgo.Id = $"R-{(cantidadActual + 1):D3}";
                nuevoRiesgo.Estado = "Sin tratar";

                _context.Risks.Add(nuevoRiesgo);

                _context.ResidualSnapshots.Add(new ResidualSnapshot
                {
                    RiskId = nuevoRiesgo.Id,
                    Fecha = DateTime.Now,
                    RiesgoInherente = nuevoRiesgo.NivelRiesgoCalculado,
                    RiesgoResidual = nuevoRiesgo.NivelRiesgoCalculado,
                    Motivo = "Registro inicial del riesgo (sin controles aplicados todavía)"
                });

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["Title"] = "Identificación de Riesgos";

            var listaRiesgos = await _context.Risks.ToListAsync();
            var listaActivos = await _context.Assets.ToListAsync();
            foreach (var risk in listaRiesgos)
            {
                var activo = listaActivos.FirstOrDefault(a => a.Id == risk.AssetId);
                risk.AssetNombre = activo != null ? activo.Nombre : "Activo no encontrado";
            }

            model.Riesgos = listaRiesgos;
            model.TotalCriticos = listaRiesgos.Count(r => r.NivelRiesgoCalculado >= 20);
            model.TotalAltos = listaRiesgos.Count(r => r.NivelRiesgoCalculado >= 10 && r.NivelRiesgoCalculado < 20);
            model.TotalMedios = listaRiesgos.Count(r => r.NivelRiesgoCalculado >= 5 && r.NivelRiesgoCalculado < 10);
            model.ActivosDisponibles = listaActivos.Select(a => new SelectListItem
            {
                Value = a.Id,
                Text = $"{a.Id} — {a.Nombre}"
            }).ToList();

            ViewBag.AmenazasMagerit = MageritCatalog.Amenazas;

            return View("Index", model);
        }

        public async Task<IActionResult> Heatmap()
        {
            var riesgos = await _context.Risks.ToListAsync();
            var activos = await _context.Assets.ToListAsync();

            var model = new RiskMatrixViewModel
            {
                Riesgos = riesgos.Select(r => new RiskItem
                {
                    Nombre = activos.FirstOrDefault(a => a.Id == r.AssetId)?.Nombre ?? "Activo",
                    Probabilidad = r.Probabilidad, 
                    Impacto = r.Impacto,
                    Color = r.NivelRiesgoCalculado >= 20 ? "#EF4444" : (r.NivelRiesgoCalculado >= 10 ? "#F59E0B" : "#10B981")
                }).ToList()
            };
            return View(model);
        }
    }
}