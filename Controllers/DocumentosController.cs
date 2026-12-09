using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SistemaTesis.Data;
using SistemaTesis.Models;
using SistemaTesis.Models.DTOs;
using SistemaTesis.Services;

namespace SistemaTesis.Controllers
{
    [Authorize]
    public class DocumentosController : Controller
    {
        private readonly ITesisService _tesisService;
        private readonly ApplicationDbContext _context;

        public DocumentosController(ITesisService tesisService, ApplicationDbContext context)
        {
            _tesisService = tesisService;
            _context = context;
        }

        private static string EscaparLike(string texto) =>
            "%" + texto.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

        private string ResolverReturnUrl(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return returnUrl;

            return Url.Action("Index", "Documentos") ?? "/Documentos";
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? filtroResolucion,
            int? anio,
            int? tipoTramite,
            string? estadoSustentacion,
            int pagina = 1)
        {
            const int registrosPorPagina = 10;
            if (pagina < 1) pagina = 1;

            var (resoluciones, totalPaginas, totalRegistros) = await _tesisService.ObtenerResolucionesPaginadasAsync(
                filtroResolucion,
                anio,
                tipoTramite,
                estadoSustentacion,
                pagina,
                registrosPorPagina
            );

            ViewBag.FiltroResolucion = filtroResolucion;
            ViewBag.AnioActual = anio;
            ViewBag.TipoTramiteActual = tipoTramite;
            ViewBag.EstadoSustentacionActual = estadoSustentacion;
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;

            var lista = resoluciones.ToList();

            ViewBag.AlumnosPorTesis = await _tesisService.ObtenerAlumnosPorTesisAsync(
                lista.Where(r => r.IdTesis.HasValue).Select(r => r.IdTesis!.Value));

            return View(lista);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarCsv(
            string? filtroResolucion,
            int? anio,
            int? tipoTramite,
            string? estadoSustentacion)
        {
            var bytes = await _tesisService.ExportarResolucionesCsvAsync(
                filtroResolucion,
                anio,
                tipoTramite,
                estadoSustentacion);

            string nombreArchivo = $"Reporte_Resoluciones_Tesis_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            return File(bytes, "text/csv; charset=utf-8", nombreArchivo);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerDetalleVistaRapidaJson(int id)
        {
            var doc = await _context.Resoluciones
                .AsNoTracking()
                .Include(r => r.Tesis!)
                    .ThenInclude(t => t.Modalidad)
                .Include(r => r.Tesis!)
                    .ThenInclude(t => t.Sede)
                .AsSplitQuery()
                .FirstOrDefaultAsync(r => r.IdDocumento == id);

            if (doc == null) return NotFound();

            var estudiantes = new List<string>();
            if (doc.IdTesis.HasValue && doc.IdTesis.Value > 0)
            {
                int tesisId = doc.IdTesis.Value;
                estudiantes = await (from te in _context.TesisEstudiantes.AsNoTracking()
                                     join e in _context.Estudiantes.AsNoTracking() on te.IdEstudiante equals e.IdEstudiante
                                     where te.IdTesis == tesisId
                                     orderby e.Apellidos, e.Nombres
                                     select $"{e.Apellidos.ToUpper()}, {e.Nombres}")
                                    .ToListAsync();
            }

            var cargos = await (from rd in _context.ResolucionDocenteCargos.AsNoTracking()
                                join d in _context.Docentes.AsNoTracking() on rd.IdDocente equals d.IdDocente
                                where rd.IdResolucion == id
                                select new
                                {
                                    rd.IdCargo,
                                    rd.IdDocente,
                                    Nombre = $"{d.Apellidos.ToUpper()}, {d.Nombres}"
                                })
                               .ToListAsync();

            var asesorObj = cargos.FirstOrDefault(c => c.IdCargo == 1);
            var presidenteObj = cargos.FirstOrDefault(c => c.IdCargo == 2);
            var secretarioObj = cargos.FirstOrDefault(c => c.IdCargo == 3);
            var vocalObj = cargos.FirstOrDefault(c => c.IdCargo == 4);

            bool asesorEsVocal = doc.IdTipoTramite == 2
                && vocalObj != null
                && (asesorObj == null || asesorObj.IdDocente == vocalObj.IdDocente);

            string? nombreAsesor = asesorObj?.Nombre ?? (asesorEsVocal ? vocalObj?.Nombre : null);

            return Json(new
            {
                idDocumento = doc.IdDocumento,
                numeroResolucion = doc.NumeroResolucion,
                fechaEmision = doc.FechaEmision?.ToString("dd/MM/yyyy") ?? "Sin fecha",
                idTipoTramite = doc.IdTipoTramite,
                tipoTramite = doc.IdTipoTramite == 1 ? "Nombramiento de Asesor" : "Nombramiento de Jurado",
                tipoResolucion = doc.IdTipoResolucion == 1 ? "Resolución Directoral (EPInf)" : "Resolución de Decanato (FCFYM-Dec.)",
                tituloTesis = doc.Tesis?.Titulo ?? "(Sin título registrado)",
                modalidad = doc.Tesis?.Modalidad?.Nombre ?? "No especificada",
                sede = doc.Tesis?.Sede?.NombreSede ?? "No especificada",
                estadoSustentacion = string.IsNullOrWhiteSpace(doc.Tesis?.EstadoSustentacion) ? "N/D" : doc.Tesis.EstadoSustentacion,
                fechaSustentacion = doc.Tesis?.FechaSustentacion?.ToString("dd/MM/yyyy") ?? "—",
                estudiantes,
                asesor = nombreAsesor ?? "No asignado",
                presidente = presidenteObj?.Nombre ?? "No asignado",
                secretario = secretarioObj?.Nombre ?? "No asignado",
                vocal = vocalObj?.Nombre ?? "No asignado",
                asesorEsVocal
            });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Nuevo(int? id, string? tituloPrecarga, int? tipoTramitePrecarga, string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                ViewBag.ReturnUrl = returnUrl;
            }
            else if (Uri.TryCreate(Request.Headers.Referer.ToString(), UriKind.Absolute, out var refUri)
                     && string.Equals(refUri.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.ReturnUrl = refUri.PathAndQuery;
            }
            else
            {
                ViewBag.ReturnUrl = Url.Action("Index", "Documentos");
            }

            ViewBag.IdDocumentoEditar = id ?? 0;
            ViewBag.EsPrecargaTesis = false;

            RegistroDocumentoDto dto;

            if (id.HasValue && id.Value > 0)
            {
                var resultadoDto = await _tesisService.ObtenerDocumentoPorIdAsync(id.Value);
                if (resultadoDto == null)
                {
                    TempData["Error"] = "El documento que intenta editar no existe.";
                    return RedirectToAction("Index");
                }
                dto = resultadoDto;

                if (!string.IsNullOrWhiteSpace(dto.TituloTesis))
                {
                    await CargarResolucionesHermanasAsync(dto.TituloTesis);
                }
            }
            else if (!string.IsNullOrWhiteSpace(tituloPrecarga))
            {
                var precargado = await ConstruirDtoNuevaResolucionDeTesisAsync(tituloPrecarga, tipoTramitePrecarga);
                if (precargado != null)
                {
                    dto = precargado;
                    ViewBag.EsPrecargaTesis = true;
                    await CargarResolucionesHermanasAsync(dto.TituloTesis);
                }
                else
                {
                    dto = new RegistroDocumentoDto { TituloTesis = _tesisService.NormalizarTitulo(tituloPrecarga) };
                }
            }
            else
            {
                dto = new RegistroDocumentoDto();
            }

            return View(dto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarDocumento(RegistroDocumentoDto dto, string? returnUrl)
        {
            ViewBag.IdDocumentoEditar = dto.IdDocumento ?? 0;

            if (dto.FechaSustentacion.HasValue && dto.FechaEmision.HasValue &&
                dto.FechaSustentacion.Value.Date < dto.FechaEmision.Value.Date)
            {
                ModelState.AddModelError(nameof(dto.FechaSustentacion), "La fecha de sustentación no puede ser anterior a la fecha de emisión de la resolución.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = ResolverReturnUrl(returnUrl);
                if (!string.IsNullOrWhiteSpace(dto.TituloTesis))
                    await CargarResolucionesHermanasAsync(dto.TituloTesis);
                return View("Nuevo", dto);
            }

            dto.NumeroResolucion = _tesisService.ComponerNumeroResolucion(
                dto.NumeroResolucion, dto.FechaEmision!.Value, dto.IdTipoResolucion);

            try
            {
                if (dto.IdDocumento.HasValue && dto.IdDocumento.Value > 0)
                {
                    await _tesisService.EditarDocumentoAsync(dto);
                    TempData["MensajeExito"] = "Documento actualizado exitosamente.";
                }
                else
                {
                    await _tesisService.RegistrarDocumentoAsync(dto);
                    TempData["MensajeExito"] = "Documento registrado exitosamente.";
                }

                return Redirect(ResolverReturnUrl(returnUrl));
            }
            catch (Exception ex)
            {
                ViewBag.ReturnUrl = ResolverReturnUrl(returnUrl);
                if (!string.IsNullOrWhiteSpace(dto.TituloTesis))
                    await CargarResolucionesHermanasAsync(dto.TituloTesis);
                ModelState.AddModelError("", $"Error al procesar el documento: {ex.Message}");
                return View("Nuevo", dto);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarDocumento(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.ResolucionDocenteCargos
                    .Where(rc => rc.IdResolucion == id)
                    .ExecuteDeleteAsync();

                int eliminados = await _context.Resoluciones
                    .Where(r => r.IdDocumento == id)
                    .ExecuteDeleteAsync();

                if (eliminados == 0)
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = "El documento no existe.";
                    return RedirectToAction("Index");
                }

                await transaction.CommitAsync();
                TempData["MensajeExito"] = "Documento eliminado correctamente.";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = $"Error al eliminar: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> BuscarDocentes(string? term, string? q)
        {
            string termBusqueda = !string.IsNullOrWhiteSpace(term) ? term : (q ?? string.Empty);
            if (string.IsNullOrWhiteSpace(termBusqueda))
                return Json(Array.Empty<object>());

            var palabras = termBusqueda.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var query = _context.Docentes.AsNoTracking().AsQueryable();

            foreach (var palabra in palabras)
            {
                string patron = EscaparLike(palabra);
                query = query.Where(d => EF.Functions.ILike(
                    ApplicationDbContext.Unaccent(d.Apellidos + " " + d.Nombres),
                    ApplicationDbContext.Unaccent(patron)));
            }

            var resultados = await query
                .OrderBy(d => d.Apellidos)
                .ThenBy(d => d.Nombres)
                .Take(50)
                .Select(d => new { id = d.IdDocente, text = $"{d.Apellidos.ToUpper()}, {d.Nombres}" })
                .ToListAsync();

            return Json(resultados);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerNombresDocentesPorIds([FromQuery] int[] ids)
        {
            if (ids == null || ids.Length == 0) return Json(Array.Empty<object>());

            var docentes = await _context.Docentes
                .AsNoTracking()
                .Where(d => ids.Contains(d.IdDocente))
                .Select(d => new { id = d.IdDocente, text = $"{d.Apellidos.ToUpper()}, {d.Nombres}" })
                .ToListAsync();

            return Json(docentes);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarTesis(string? term)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 3)
                    return Json(Array.Empty<object>());

                var resultados = await _tesisService.BuscarTesisPorTituloAsync(term.Trim());
                return Json(resultados);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerResumenTesisPorTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                return Json(new { encontrado = false });

            var tesisRows = await BuscarRegistrosTesisPorTituloAsync(titulo);
            if (tesisRows.Count == 0)
                return Json(new { encontrado = false });

            string tituloCanonical = tesisRows[0].Titulo;
            var idsTesis = tesisRows.Select(t => t.IdTesis).ToList();

            var resoluciones = await _context.Resoluciones
                .AsNoTracking()
                .Where(r => r.IdTesis.HasValue && idsTesis.Contains(r.IdTesis.Value))
                .OrderBy(r => r.FechaEmision)
                .ThenBy(r => r.IdDocumento)
                .Select(r => new
                {
                    idDocumento = r.IdDocumento,
                    numeroResolucion = r.NumeroResolucion,
                    idTipoTramite = r.IdTipoTramite,
                    tramite = r.IdTipoTramite == 1 ? "Asesor" : "Jurado",
                    fechaEmision = r.FechaEmision
                })
                .ToListAsync();

            var idsRes = resoluciones.Select(r => r.idDocumento).ToList();

            var asesor = await (from rd in _context.ResolucionDocenteCargos.AsNoTracking()
                                join d in _context.Docentes.AsNoTracking() on rd.IdDocente equals d.IdDocente
                                where idsRes.Contains(rd.IdResolucion) && rd.IdCargo == 1
                                orderby rd.IdResolucion descending
                                select $"{d.Apellidos.ToUpper()}, {d.Nombres}")
                               .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(asesor))
            {
                var idsJuradoPre2024 = resoluciones
                    .Where(r => r.idTipoTramite == 2 && r.fechaEmision.HasValue && r.fechaEmision.Value.Year < 2024)
                    .Select(r => r.idDocumento)
                    .ToList();

                if (idsJuradoPre2024.Count > 0)
                {
                    asesor = await (from rd in _context.ResolucionDocenteCargos.AsNoTracking()
                                    join d in _context.Docentes.AsNoTracking() on rd.IdDocente equals d.IdDocente
                                    where idsJuradoPre2024.Contains(rd.IdResolucion) && rd.IdCargo == 4
                                    orderby rd.IdResolucion descending
                                    select $"{d.Apellidos.ToUpper()}, {d.Nombres}")
                                   .FirstOrDefaultAsync();
                }
            }

            var listaAlumnos = await (from te in _context.TesisEstudiantes.AsNoTracking()
                                      join e in _context.Estudiantes.AsNoTracking() on te.IdEstudiante equals e.IdEstudiante
                                      where idsTesis.Contains(te.IdTesis)
                                      orderby e.Apellidos, e.Nombres
                                      select $"{e.Apellidos.ToUpper()}, {e.Nombres}")
                                     .Distinct()
                                     .ToListAsync();

            return Json(new
            {
                encontrado = true,
                titulo = tituloCanonical,
                resoluciones = resoluciones.Select(r => new
                {
                    r.idDocumento,
                    r.numeroResolucion,
                    r.idTipoTramite,
                    r.tramite
                }),
                asesor,
                estudiantes = listaAlumnos
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearDocenteAjax(string nombres, string apellidos)
        {
            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
                return BadRequest(new { mensaje = "Nombres y apellidos son obligatorios." });

            try
            {
                string nomLimpio = Regex.Replace(nombres.Trim(), @"\s+", " ");
                string apeLimpio = Regex.Replace(apellidos.Trim(), @"\s+", " ");

                var duplicado = await _context.Docentes
                    .AsNoTracking()
                    .Where(d =>
                        EF.Functions.ILike(ApplicationDbContext.Unaccent(d.Nombres), ApplicationDbContext.Unaccent(nomLimpio)) &&
                        EF.Functions.ILike(ApplicationDbContext.Unaccent(d.Apellidos), ApplicationDbContext.Unaccent(apeLimpio)))
                    .Select(d => new { d.Apellidos, d.Nombres })
                    .FirstOrDefaultAsync();

                if (duplicado != null)
                {
                    return BadRequest(new
                    {
                        mensaje = $"El docente '{duplicado.Apellidos.ToUpper()}, {duplicado.Nombres}' ya se encuentra registrado en el sistema."
                    });
                }

                var nuevoDocente = new Docente
                {
                    Nombres = nomLimpio,
                    Apellidos = apeLimpio
                };
                _context.Docentes.Add(nuevoDocente);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    id = nuevoDocente.IdDocente,
                    text = $"{nuevoDocente.Apellidos.ToUpper()}, {nuevoDocente.Nombres}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Error al registrar: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ValidarEstudiante(string nombres, string apellidos)
        {
            var resultado = await _tesisService.ValidarEstudiantePorNombreAsync(nombres, apellidos);
            return Json(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarResolucionesModal(string term)
        {
            var resultados = await _tesisService.BuscarResolucionesModalAsync(term);
            return Json(resultados);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerDetalleResolucionJson(int id)
        {
            var dto = await _tesisService.ObtenerDocumentoPorIdAsync(id);
            if (dto == null) return NotFound();
            return Json(dto);
        }

        private async Task<List<Tesis>> BuscarRegistrosTesisPorTituloAsync(string titulo)
        {
            string tituloNormalizado = _tesisService.NormalizarTitulo(titulo);

            var exactas = await _context.Tesis
                .AsNoTracking()
                .Where(t => t.Titulo == tituloNormalizado)
                .OrderByDescending(t => t.IdTesis)
                .ToListAsync();

            if (exactas.Count > 0)
                return exactas;

            return await _context.Tesis
                .AsNoTracking()
                .Where(t => EF.Functions.ILike(
                    ApplicationDbContext.Unaccent(t.Titulo),
                    ApplicationDbContext.Unaccent(tituloNormalizado)))
                .OrderByDescending(t => t.IdTesis)
                .ToListAsync();
        }

        private async Task CargarResolucionesHermanasAsync(string titulo)
        {
            var tesisRows = await BuscarRegistrosTesisPorTituloAsync(titulo);
            if (tesisRows.Count == 0) return;

            var idsTesis = tesisRows.Select(t => t.IdTesis).ToList();

            var hermanas = await _context.Resoluciones
                .AsNoTracking()
                .Where(r => r.IdTesis.HasValue && idsTesis.Contains(r.IdTesis.Value))
                .OrderBy(r => r.FechaEmision)
                .ThenBy(r => r.IdDocumento)
                .Select(r => new
                {
                    r.IdDocumento,
                    r.NumeroResolucion,
                    r.IdTipoTramite,
                    Tramite = r.IdTipoTramite == 1 ? "Asesor" : "Jurado"
                })
                .ToListAsync();

            if (hermanas.Count > 0)
            {
                ViewBag.ResolucionesHermanas = hermanas;
            }
        }

        private async Task<RegistroDocumentoDto?> ConstruirDtoNuevaResolucionDeTesisAsync(string titulo, int? tipoTramiteForzado = null)
        {
            var tesisRows = await BuscarRegistrosTesisPorTituloAsync(titulo);
            if (tesisRows.Count == 0) return null;

            var ultimaTesis = tesisRows[0];
            var idsTesis = tesisRows.Select(t => t.IdTesis).ToList();

            var sust = tesisRows
                .FirstOrDefault(x => x.FechaSustentacion != null ||
                                     (!string.IsNullOrWhiteSpace(x.EstadoSustentacion) && x.EstadoSustentacion != "N/D"));

            var resoluciones = await _context.Resoluciones
                .AsNoTracking()
                .Where(r => r.IdTesis.HasValue && idsTesis.Contains(r.IdTesis.Value))
                .OrderByDescending(r => r.FechaEmision)
                .ThenByDescending(r => r.IdDocumento)
                .ToListAsync();

            var idsRes = resoluciones.Select(r => r.IdDocumento).ToList();

            var asesorId = await _context.ResolucionDocenteCargos
                .AsNoTracking()
                .Where(rd => idsRes.Contains(rd.IdResolucion) && rd.IdCargo == 1)
                .OrderByDescending(rd => rd.IdResolucion)
                .Select(rd => (int?)rd.IdDocente)
                .FirstOrDefaultAsync();

            if (!asesorId.HasValue)
            {
                var idsJuradoPre2024 = resoluciones
                    .Where(r => r.IdTipoTramite == 2 && r.FechaEmision.HasValue && r.FechaEmision.Value.Year < 2024)
                    .Select(r => r.IdDocumento)
                    .ToList();

                if (idsJuradoPre2024.Count > 0)
                {
                    asesorId = await _context.ResolucionDocenteCargos
                        .AsNoTracking()
                        .Where(rd => idsJuradoPre2024.Contains(rd.IdResolucion) && rd.IdCargo == 4)
                        .OrderByDescending(rd => rd.IdResolucion)
                        .Select(rd => (int?)rd.IdDocente)
                        .FirstOrDefaultAsync();
                }
            }

            var estudiantes = await (from te in _context.TesisEstudiantes.AsNoTracking()
                                     join e in _context.Estudiantes.AsNoTracking() on te.IdEstudiante equals e.IdEstudiante
                                     where idsTesis.Contains(te.IdTesis)
                                     orderby e.Apellidos, e.Nombres
                                     select new EstudianteInputDto
                                     {
                                         IdEstudiante = e.IdEstudiante,
                                         Nombres = e.Nombres,
                                         Apellidos = e.Apellidos
                                     })
                                    .Distinct()
                                    .ToListAsync();

            bool yaTieneAsesor = resoluciones.Any(r => r.IdTipoTramite == 1);
            bool yaTieneJurado = resoluciones.Any(r => r.IdTipoTramite == 2);

            int tramiteDestino;
            if (tipoTramiteForzado.HasValue && (tipoTramiteForzado.Value == 1 || tipoTramiteForzado.Value == 2))
            {
                tramiteDestino = tipoTramiteForzado.Value;
            }
            else if (yaTieneJurado && !yaTieneAsesor)
            {
                tramiteDestino = 1;
            }
            else
            {
                tramiteDestino = 2;
            }

            var ultimaRes = resoluciones.FirstOrDefault();

            return new RegistroDocumentoDto
            {
                IdDocumento = null,
                TituloTesis = ultimaTesis.Titulo,
                IdModalidad = ultimaTesis.IdModalidad,
                IdSede = ultimaTesis.IdSede,
                EstadoSustentacion = string.IsNullOrWhiteSpace(sust?.EstadoSustentacion) ? "N/D" : sust.EstadoSustentacion,
                FechaSustentacion = sust?.FechaSustentacion,
                IdTipoResolucion = ultimaRes?.IdTipoResolucion ?? 1,
                IdTipoTramite = tramiteDestino,
                NumeroResolucion = string.Empty,
                FechaEmision = null,
                IdDocenteAsesor = asesorId,
                Estudiantes = estudiantes
            };
        }
    }
}