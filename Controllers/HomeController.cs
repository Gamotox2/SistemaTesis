using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaTesis.Data;
using SistemaTesis.Models;
using SistemaTesis.Models.ViewModels;

namespace SistemaTesis.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var anioActual = DateTime.Now.Year;

            // Consultas a PostgreSQL con .AsNoTracking()
            var totalResoluciones = await _context.Resoluciones.AsNoTracking().CountAsync();
            var totalDocentes = await _context.Docentes.AsNoTracking().CountAsync();
            var resolucionesAnioActual = await _context.Resoluciones.AsNoTracking()
                .CountAsync(r => r.FechaEmision.HasValue && r.FechaEmision.Value.Year == anioActual);

            var totalTesisSustentadas = await _context.Tesis.AsNoTracking()
                .CountAsync(t => t.EstadoSustentacion == "Sustentada");
            var totalTesisPendientes = await _context.Tesis.AsNoTracking()
                .CountAsync(t => t.EstadoSustentacion == "Pendiente");
            var totalTesisNd = await _context.Tesis.AsNoTracking()
                .CountAsync(t => string.IsNullOrEmpty(t.EstadoSustentacion) || t.EstadoSustentacion == "N/D");

            var ultimasResoluciones = await _context.Resoluciones
                .AsNoTracking()
                .Include(r => r.Tesis)
                .OrderByDescending(r => r.FechaEmision ?? DateTime.MinValue)
                .ThenByDescending(r => r.IdDocumento)
                .Take(5)
                .Select(r => new UltimaResolucionDto
                {
                    IdDocumento = r.IdDocumento,
                    NumeroResolucion = r.NumeroResolucion,
                    FechaEmision = r.FechaEmision,
                    IdTipoTramite = r.IdTipoTramite,
                    TipoTramite = r.IdTipoTramite == 1 ? "Nombramiento de Asesor" : "Nombramiento de Jurado",
                    TituloTesis = r.Tesis != null ? r.Tesis.Titulo : null,
                    EstadoSustentacion = r.Tesis != null && !string.IsNullOrWhiteSpace(r.Tesis.EstadoSustentacion)
                        ? r.Tesis.EstadoSustentacion
                        : "N/D"
                })
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                TotalResoluciones = totalResoluciones,
                TotalDocentes = totalDocentes,
                ResolucionesAnioActual = resolucionesAnioActual,
                TotalTesisSustentadas = totalTesisSustentadas,
                TotalTesisPendientes = totalTesisPendientes,
                TotalTesisNoDefinidas = totalTesisNd,
                AnioActual = anioActual,
                UltimasResoluciones = ultimasResoluciones
            };

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
