using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaTesis.Data;
using SistemaTesis.Models.DTOs;

namespace SistemaTesis.Controllers
{
    [Authorize]
    public class ConsultaAlumnoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConsultaAlumnoController(ApplicationDbContext context)
        {
            _context = context;
        }

        private static string NombreTramite(int id) => id switch
        {
            1 => "Nombramiento de Asesor",
            2 => "Nombramiento de Jurado",
            _ => $"Trámite {id}"
        };

        private static string NombreTipoResolucion(int id) => id switch
        {
            1 => "Resolución Directoral",
            2 => "Resolución de Decanato",
            _ => $"Tipo {id}"
        };

        private static string NombreCargo(int id) => id switch
        {
            1 => "Asesor",
            2 => "Presidente",
            3 => "Secretario",
            4 => "Vocal",
            _ => $"Cargo {id}"
        };

        // ------------------------------------------------------------------
        // Autocompletado de alumnos (Select2). Busca por cualquier parte del
        // nombre o apellido, sin importar mayúsculas, tildes ni orden.
        // ------------------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> BuscarEstudiantes(string? term, string? q)
        {
            string filtro = !string.IsNullOrWhiteSpace(term) ? term : (q ?? string.Empty);
            if (string.IsNullOrWhiteSpace(filtro))
                return Json(Array.Empty<object>());

            var palabras = filtro.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var query = _context.Estudiantes.AsNoTracking().AsQueryable();
            foreach (var palabra in palabras)
            {
                string patron = "%" + palabra.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
                query = query.Where(e => EF.Functions.ILike(
                    ApplicationDbContext.Unaccent(e.Apellidos + " " + e.Nombres),
                    ApplicationDbContext.Unaccent(patron)));
            }

            var lista = await query
                .OrderBy(e => e.Apellidos)
                .ThenBy(e => e.Nombres)
                .Take(50)
                .Select(e => new { e.IdEstudiante, e.Apellidos, e.Nombres })
                .ToListAsync();

            // Deduplicación en memoria por Apellidos y Nombres normalizados
            var listaDeduplicada = lista
                .GroupBy(e => new { Ape = e.Apellidos.Trim().ToUpper(), Nom = e.Nombres.Trim().ToUpper() })
                .Select(g => g.First())
                .ToList();

            return Json(listaDeduplicada.Select(e => new
            {
                id = e.IdEstudiante,
                text = $"{e.Apellidos.ToUpper()}, {e.Nombres}"
            }));
        }

        [HttpGet]
        public async Task<IActionResult> Index(ConsultaAlumnoFiltroDto filtro)
        {
            ViewBag.Filtro = filtro;

            // Textos para precargar los buscadores Select2 al volver a mostrar la página
            if (filtro.IdEstudiante.HasValue)
            {
                var e = await _context.Estudiantes.AsNoTracking()
                    .Where(x => x.IdEstudiante == filtro.IdEstudiante.Value)
                    .Select(x => new { x.Nombres, x.Apellidos })
                    .FirstOrDefaultAsync();
                ViewBag.EstudianteTexto = e != null ? $"{e.Apellidos.ToUpper()}, {e.Nombres}" : null;
            }

            if (filtro.IdDocente.HasValue)
            {
                var d = await _context.Docentes.AsNoTracking()
                    .Where(x => x.IdDocente == filtro.IdDocente.Value)
                    .Select(x => new { x.Nombres, x.Apellidos })
                    .FirstOrDefaultAsync();
                ViewBag.DocenteTexto = d != null ? $"{d.Apellidos.ToUpper()}, {d.Nombres}" : null;
            }

            ConsultaAlumnoResultadoDto? resultado = null;
            if (filtro.IdEstudiante.HasValue)
            {
                resultado = await ConsultarAsync(filtro);
                ViewBag.AlumnoNoEncontrado = resultado == null;
            }

            return View(resultado);
        }

        private async Task<ConsultaAlumnoResultadoDto?> ConsultarAsync(ConsultaAlumnoFiltroDto f)
        {
            int idEstudiante = f.IdEstudiante!.Value;

            var est = await _context.Estudiantes.AsNoTracking()
                .Where(e => e.IdEstudiante == idEstudiante)
                .Select(e => new { e.Nombres, e.Apellidos })
                .FirstOrDefaultAsync();

            if (est == null) return null;

            // Obtener todos los IDs de estudiantes que compartan nombres y apellidos (ignorando tildes y mayúsculas)
            var todosLosIdsAlumno = await _context.Estudiantes.AsNoTracking()
                .Where(e =>
                    EF.Functions.ILike(ApplicationDbContext.Unaccent(e.Nombres), ApplicationDbContext.Unaccent(est.Nombres)) &&
                    EF.Functions.ILike(ApplicationDbContext.Unaccent(e.Apellidos), ApplicationDbContext.Unaccent(est.Apellidos)))
                .Select(e => e.IdEstudiante)
                .ToListAsync();

            // Tesis en las que participa el alumno por cualquiera de sus IDs registrados
            var tesisIds = await _context.TesisEstudiantes.AsNoTracking()
                .Where(te => todosLosIdsAlumno.Contains(te.IdEstudiante))
                .Select(te => te.IdTesis)
                .Distinct()
                .ToListAsync();

            var baseQuery = _context.Resoluciones.AsNoTracking()
                .Where(r => r.IdTesis.HasValue && tesisIds.Contains(r.IdTesis.Value));

            int totalAlumno = await baseQuery.CountAsync();

            var query = baseQuery;
            if (f.IdDocente.HasValue)
            {
                var rdc = _context.ResolucionDocenteCargos.AsNoTracking()
                    .Where(x => x.IdDocente == f.IdDocente.Value);
                if (f.IdCargo.HasValue)
                    rdc = rdc.Where(x => x.IdCargo == f.IdCargo.Value);

                query = query.Where(r => rdc.Any(x => x.IdResolucion == r.IdDocumento));
            }

            var resoluciones = await query
                .OrderBy(r => r.FechaEmision)
                .ThenBy(r => r.IdDocumento)
                .Select(r => new
                {
                    r.IdDocumento,
                    r.NumeroResolucion,
                    r.FechaEmision,
                    r.IdTipoTramite,
                    r.IdTipoResolucion,
                    r.IdTesis,
                    Titulo = r.Tesis != null ? r.Tesis.Titulo : null,
                    Anio = r.Tesis != null ? r.Tesis.AnioSustentacion ?? 0 : 0,                    
                    Estado = r.Tesis != null ? r.Tesis.EstadoSustentacion : null,
                    FechaSust = r.Tesis != null ? r.Tesis.FechaSustentacion : null,
                    Modalidad = r.Tesis != null && r.Tesis.Modalidad != null ? r.Tesis.Modalidad.Nombre : null,
                    Sede = r.Tesis != null && r.Tesis.Sede != null ? r.Tesis.Sede.NombreSede : null
                })
                .ToListAsync();

            var resultado = new ConsultaAlumnoResultadoDto
            {
                IdEstudiante = idEstudiante,
                NombreCompleto = $"{est.Apellidos.ToUpper()}, {est.Nombres}",
                TotalResolucionesAlumno = totalAlumno
            };

            if (resoluciones.Count == 0) return resultado;

            var idsResolucion = resoluciones.Select(r => r.IdDocumento).ToList();
            var docentes = await (from rd in _context.ResolucionDocenteCargos.AsNoTracking()
                                  join d in _context.Docentes.AsNoTracking() on rd.IdDocente equals d.IdDocente
                                  where idsResolucion.Contains(rd.IdResolucion)
                                  select new { rd.IdResolucion, rd.IdDocente, rd.IdCargo, d.Nombres, d.Apellidos })
                                 .ToListAsync();

            // Compañeros de tesis (excluyendo todas las variantes del alumno actual)
            var idsTesis = resoluciones.Where(r => r.IdTesis.HasValue).Select(r => r.IdTesis!.Value).Distinct().ToList();
            var companeros = await (from te in _context.TesisEstudiantes.AsNoTracking()
                                    join e in _context.Estudiantes.AsNoTracking() on te.IdEstudiante equals e.IdEstudiante
                                    where idsTesis.Contains(te.IdTesis) && !todosLosIdsAlumno.Contains(te.IdEstudiante)
                                    orderby e.Apellidos, e.Nombres
                                    select new { te.IdTesis, e.Apellidos, e.Nombres })
                                   .ToListAsync();

            foreach (var r in resoluciones)
            {
                resultado.Resoluciones.Add(new ResolucionAlumnoDto
                {
                    IdResolucion = r.IdDocumento,
                    NumeroResolucion = r.NumeroResolucion,
                    FechaEmision = r.FechaEmision,
                    TipoTramite = NombreTramite(r.IdTipoTramite),
                    TipoResolucion = NombreTipoResolucion(r.IdTipoResolucion),
                    Titulo = r.Titulo ?? "(Sin tesis)",
                    Modalidad = r.Modalidad,
                    Sede = r.Sede,
                    AnioSustentacion = r.Anio > 0 ? r.Anio : null,
                    EstadoSustentacion = string.IsNullOrWhiteSpace(r.Estado) ? "N/D" : r.Estado,
                    FechaSustentacion = r.FechaSust,
                    Companeros = companeros
                        .Where(c => c.IdTesis == r.IdTesis)
                        .Select(c => $"{c.Apellidos.ToUpper()}, {c.Nombres}")
                        .Distinct()
                        .ToList(),
                    Docentes = docentes
                        .Where(d => d.IdResolucion == r.IdDocumento)
                        .OrderBy(d => d.IdCargo)
                        .Select(d => new DocenteCargoDto
                        {
                            IdDocente = d.IdDocente,
                            Nombre = $"{d.Apellidos.ToUpper()}, {d.Nombres}",
                            IdCargo = d.IdCargo,
                            Cargo = NombreCargo(d.IdCargo)
                        })
                        .ToList()
                });
            }

            return resultado;
        }
    }
}