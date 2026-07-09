using FireFlySOC.Models;
using FireFlySOC.Models.Catalogs;
using FireFlySOC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class TreatmentsController : Controller
    {
        private readonly AppDbContext _context;

        public TreatmentsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Tratamiento del Riesgo";

            var controlesDb = await _context.Controls.ToListAsync();
            var riesgosDb = await _context.Risks.ToListAsync();

            var viewModel = new TreatmentIndexViewModel
            {
                Controles = controlesDb,
                RiesgosMitigar = controlesDb.Count(c => c.Estrategia == "Mitigar"),
                RiesgosTransferir = controlesDb.Count(c => c.Estrategia == "Transferir"),
                RiesgosAceptar = controlesDb.Count(c => c.Estrategia == "Aceptar"),
                RiesgosEvitar = controlesDb.Count(c => c.Estrategia == "Evitar")
            };

            ViewBag.RiesgosDisponibles = riesgosDb.Select(r => new SelectListItem
            {
                Value = r.Id,
                Text = $"{r.Id} — {r.DescripcionRiesgo} ({r.Criticidad})"
            }).ToList();

            ViewBag.ControlesIsoCatalogo = IsoControlsCatalog.Controles;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Control nuevoControl)
        {
            if (ModelState.IsValid)
            {
                int cantidad = await _context.Controls.CountAsync();
                nuevoControl.Id = $"C-{(cantidad + 1):D3}";
                nuevoControl.Estado = "Pendiente"; 

                _context.Controls.Add(nuevoControl);

                var riesgoAsociado = await _context.Risks.FindAsync(nuevoControl.RiesgoId);
                if (riesgoAsociado != null && riesgoAsociado.Estado == "Sin tratar")
                {
                    riesgoAsociado.Estado = "En tratamiento";
                }

                await _context.SaveChangesAsync();
                if (riesgoAsociado != null)
                {
                    await RegistrarSnapshotAsync(riesgoAsociado.Id,
                        $"Nuevo control registrado: {nuevoControl.CodigoISO} — {nuevoControl.Nombre}");
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarEstado(string id, string nuevoEstado)
        {
            var estadosValidos = new[] { "Pendiente", "En curso", "Implementado" };
            var control = await _context.Controls.FindAsync(id);

            if (control != null && estadosValidos.Contains(nuevoEstado) && control.Estado != nuevoEstado)
            {
                var estadoAnterior = control.Estado;
                control.Estado = nuevoEstado;

                var riesgo = await _context.Risks.FindAsync(control.RiesgoId);
                if (riesgo != null)
                {
                    var otrosControles = await _context.Controls
                        .Where(c => c.RiesgoId == riesgo.Id && c.Id != control.Id)
                        .ToListAsync();

                    if (nuevoEstado == "Implementado" && otrosControles.All(c => c.Estado == "Implementado"))
                    {
                        riesgo.Estado = "Tratado";
                    }

                    await _context.SaveChangesAsync();

                    await RegistrarSnapshotAsync(riesgo.Id,
                        $"Control {control.CodigoISO} cambió de \"{estadoAnterior}\" a \"{nuevoEstado}\"");
                    await _context.SaveChangesAsync();
                }
                else
                {
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task RegistrarSnapshotAsync(string riesgoId, string motivo)
        {
            var riesgo = await _context.Risks.FindAsync(riesgoId);
            if (riesgo == null) return;

            var controlesDelRiesgo = await _context.Controls
                .Where(c => c.RiesgoId == riesgoId)
                .ToListAsync();

            int inherente = riesgo.NivelRiesgoCalculado;
            int residual = ResidualCalculator.Calcular(inherente, controlesDelRiesgo);

            _context.ResidualSnapshots.Add(new ResidualSnapshot
            {
                RiskId = riesgoId,
                Fecha = DateTime.Now,
                RiesgoInherente = inherente,
                RiesgoResidual = residual,
                Motivo = motivo
            });
        }
    }
}