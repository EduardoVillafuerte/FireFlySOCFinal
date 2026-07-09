using FireFlySOC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly AppDbContext _context;

        public SettingsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Configuración del Sistema";

            var settings = await _context.SystemSettings.FirstOrDefaultAsync();

            if (settings == null)
            {
                settings = new SystemSetting
                {
                    UmbralAceptacion = 4,
                    MetodoValoracion = "Probabilidad × Impacto (1–5)",
                    MarcoReferencia = "ISO/IEC 27002:2022",
                    FrecuenciaMonitoreo = "Semanal",
                    ResponsableMonitoreo = "Analista de Seguridad"
                };
                _context.SystemSettings.Add(settings);
                await _context.SaveChangesAsync();
            }

            var viewModel = new SettingsViewModel
            {
                Parametros = settings,
                Usuarios = new List<UserRoleItem>()
                {
                    new UserRoleItem { Iniciales = "JM", Nombre = "J. Morales", Cargo = "Analista Seguridad", Rol = "Admin", AvatarCss = "", RolCss = "tag-info" },
                    new UserRoleItem { Iniciales = "RP", Nombre = "R. Pinto", Cargo = "Infraestructura", Rol = "Editor", AvatarCss = "background:rgba(245,158,11,0.2);color:#FCD34D", RolCss = "tag-medium" }
                }
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SettingsViewModel model)
        {
            var currentSettings = await _context.SystemSettings.ToListAsync();
            _context.SystemSettings.RemoveRange(currentSettings);

            _context.SystemSettings.Add(model.Parametros);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}