using FireFlySOC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class AssetsController : Controller
    {
        private readonly AppDbContext _context;

        public AssetsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Valoración de Activos";

            var activosDb = await _context.Assets.ToListAsync();
            var empresasDb = await _context.Empresas.ToListAsync();
            foreach (var activo in activosDb)
            {
                var empresa = empresasDb.FirstOrDefault(e => e.Id == activo.EmpresaId);
                activo.EmpresaNombre = empresa != null ? empresa.Nombre : "Sin empresa asignada";
            }
            ViewBag.EmpresasDisponibles = empresasDb;

            var riesgosDb = await _context.Risks.ToListAsync();
            ViewBag.RiesgosPorActivo = riesgosDb
                .GroupBy(r => r.AssetId)
                .ToDictionary(g => g.Key, g => g.ToList());

            return View(activosDb);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Asset nuevoActivo)
        {
            if (ModelState.IsValid)
            {
                int cantidadActual = await _context.Assets.CountAsync();
                nuevoActivo.Id = $"A-{(cantidadActual + 1):D3}";

                _context.Assets.Add(nuevoActivo);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["Title"] = "Valoración de Activos";
            var activosLista = await _context.Assets.ToListAsync();
            var empresasLista = await _context.Empresas.ToListAsync();
            foreach (var activo in activosLista)
            {
                var empresa = empresasLista.FirstOrDefault(e => e.Id == activo.EmpresaId);
                activo.EmpresaNombre = empresa != null ? empresa.Nombre : "Sin empresa asignada";
            }
            ViewBag.EmpresasDisponibles = empresasLista;
            var riesgosLista = await _context.Risks.ToListAsync();
            ViewBag.RiesgosPorActivo = riesgosLista
                .GroupBy(r => r.AssetId)
                .ToDictionary(g => g.Key, g => g.ToList());
            return View("Index", activosLista);
        }
    }
}