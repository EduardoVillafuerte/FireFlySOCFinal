using FireFlySOC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class CommsController : Controller
    {
        private readonly AppDbContext _context;

        public CommsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Comunicación, Consulta y Reportes";

            var viewModel = new CommsViewModel
            {
                HistorialReciente = await _context.Observations.OrderByDescending(o => o.Fecha).ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CommsViewModel model)
        {
            var obs = model.NuevaObservacion;
            int cantidad = await _context.Observations.CountAsync();
            obs.Id = $"OBS-{(cantidad + 1):D3}";
            obs.Fecha = DateTime.Now;

            _context.Observations.Add(obs);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}