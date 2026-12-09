using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaTesis.Data;
using SistemaTesis.Models.DTOs;

namespace SistemaTesis.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(ReporteFiltroDto filtro)
        {
            bool buscado = Request.Query.Count > 0;

            ViewBag.Filtro = filtro;
            ViewBag.Buscado = buscado;

            if (filtro.IdDocente.HasValue)
            {
                var d = await _context.Docentes.AsNoTracking()
                    .Where(x => x.IdDocente == filtro.IdDocente.Value)
                    .Select(x => new { x.Nombres, x.Apellidos })
                    .FirstOrDefaultAsync();
                ViewBag.DocenteTexto = d != null ? $"{d.Apellidos.ToUpper()}, {d.Nombres}" : null;
            }

            var filas = buscado ? await ConsultarAsync(filtro) : new List<ReporteFilaDto>();
            return View(filas);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarCsv(ReporteFiltroDto filtro)
        {
            var filas = await ConsultarAsync(filtro);

            var sb = new StringBuilder();
            sb.AppendLine("Alumnos,Título,Nº Resolución,Fecha,Docentes y cargos");
            foreach (var f in filas)
            {
                sb.AppendLine(string.Join(",",
                    Csv(f.Alumnos), Csv(f.Titulo), Csv(f.NumeroResolucion), Csv(f.FechaEmision?.ToString("dd/MM/yyyy") ?? "Sin fecha"),
                    Csv(string.Join("; ", f.Docentes.Select(d => $"{d.Cargo}: {d.Nombre}")))));
            }

            var bytes = new UTF8Encoding(true).GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();

            return File(bytes, "text/csv", $"reporte_resoluciones_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        private static string NombreCargo(int id) => id switch
        {
            1 => "Asesor",
            2 => "Presidente",
            3 => "Secretario",
            4 => "Vocal",
            _ => $"Cargo {id}"
        };

        private static string Csv(string valor) => "\"" + (valor ?? "").Replace("\"", "\"\"") + "\"";

        private async Task<List<ReporteFilaDto>> ConsultarAsync(ReporteFiltroDto f)
        {
            var query = _context.Resoluciones.AsNoTracking().AsQueryable();

            int? desde = f.AnioDesde > 0 ? f.AnioDesde : null;
            int? hasta = f.AnioHasta > 0 ? f.AnioHasta : null;
            if (desde.HasValue && hasta.HasValue && desde > hasta)
                (desde, hasta) = (hasta, desde);

            if (desde.HasValue)
                query = query.Where(r => r.FechaEmision.HasValue && r.FechaEmision.Value.Year >= desde.Value);
            if (hasta.HasValue)
                query = query.Where(r => r.FechaEmision.HasValue && r.FechaEmision.Value.Year <= hasta.Value);

            if (f.IdTipoTramite.HasValue)
                query = query.Where(r => r.IdTipoTramite == f.IdTipoTramite.Value);

            if (f.IdTipoResolucion.HasValue)
                query = query.Where(r => r.IdTipoResolucion == f.IdTipoResolucion.Value);

            if (f.IdDocente.HasValue || f.IdCargo.HasValue)
            {
                var rdc = _context.ResolucionDocenteCargos.AsNoTracking().AsQueryable();
                if (f.IdDocente.HasValue) rdc = rdc.Where(x => x.IdDocente == f.IdDocente.Value);
                if (f.IdCargo.HasValue) rdc = rdc.Where(x => x.IdCargo == f.IdCargo.Value);

                query = query.Where(r => rdc.Any(x => x.IdResolucion == r.IdDocumento));
            }

            var datos = await query
                .OrderByDescending(r => r.FechaEmision)
                .ThenByDescending(r => r.IdDocumento)
                .Select(r => new
                {
                    r.IdDocumento,
                    r.NumeroResolucion,
                    r.FechaEmision,
                    r.IdTesis,
                    Titulo = r.Tesis != null ? r.Tesis.Titulo : "(Sin tesis)"
                })
                .ToListAsync();

            var idsTesis = datos.Where(d => d.IdTesis.HasValue).Select(d => d.IdTesis!.Value).Distinct().ToList();
            var alumnosRaw = idsTesis.Count == 0
                ? new List<(int IdTesis, string Nombre)>()
                : (await (from te in _context.TesisEstudiantes.AsNoTracking()
                          join e in _context.Estudiantes.AsNoTracking() on te.IdEstudiante equals e.IdEstudiante
                          where idsTesis.Contains(te.IdTesis)
                          orderby e.Apellidos, e.Nombres
                          select new { te.IdTesis, Nombre = e.Apellidos + " " + e.Nombres })
                         .ToListAsync())
                         .Select(x => (x.IdTesis, x.Nombre))
                         .ToList();

            var alumnosPorTesis = alumnosRaw
                .GroupBy(x => x.IdTesis)
                .ToDictionary(g => g.Key, g => string.Join("; ", g.Select(x => x.Nombre)));

            var idsResolucion = datos.Select(d => d.IdDocumento).ToList();
            var docentes = idsResolucion.Count == 0
                ? new()
                : await (from rd in _context.ResolucionDocenteCargos.AsNoTracking()
                         join doc in _context.Docentes.AsNoTracking() on rd.IdDocente equals doc.IdDocente
                         where idsResolucion.Contains(rd.IdResolucion)
                         select new { rd.IdResolucion, rd.IdDocente, rd.IdCargo, doc.Nombres, doc.Apellidos })
                        .ToListAsync();

            return datos.Select(d => new ReporteFilaDto
            {
                NumeroResolucion = d.NumeroResolucion,
                FechaEmision = d.FechaEmision,
                Titulo = d.Titulo,
                Alumnos = d.IdTesis.HasValue && alumnosPorTesis.TryGetValue(d.IdTesis.Value, out var al) ? al : string.Empty,
                Docentes = docentes
                    .Where(x => x.IdResolucion == d.IdDocumento)
                    .OrderBy(x => x.IdCargo).ThenBy(x => x.Apellidos).ThenBy(x => x.Nombres)
                    .Select(x => new DocenteCargoDto
                    {
                        IdDocente = x.IdDocente,
                        Nombre = $"{x.Apellidos.ToUpper()}, {x.Nombres}",
                        IdCargo = x.IdCargo,
                        Cargo = NombreCargo(x.IdCargo)
                    })
                    .ToList()
            }).ToList();
        }
    }
}