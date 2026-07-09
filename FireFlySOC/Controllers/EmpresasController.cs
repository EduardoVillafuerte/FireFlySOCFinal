using FireFlySOC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class EmpresasController : Controller
    {
        private readonly AppDbContext _context;

        public EmpresasController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Empresas / Organizaciones";

            var empresasDb = await _context.Empresas.ToListAsync();
            var activosDb = await _context.Assets.ToListAsync();

            ViewBag.ActivosPorEmpresa = activosDb
                .GroupBy(a => a.EmpresaId)
                .ToDictionary(g => g.Key, g => g.Count());

            return View(empresasDb);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empresa nuevaEmpresa)
        {
            if (ModelState.IsValid)
            {
                int cantidadActual = await _context.Empresas.CountAsync();
                nuevaEmpresa.Id = $"E-{(cantidadActual + 1):D3}";

                _context.Empresas.Add(nuevaEmpresa);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
