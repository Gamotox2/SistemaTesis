using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaTesis.Data;
using SistemaTesis.Models;
using SistemaTesis.Models.DTOs;

namespace SistemaTesis.Services
{
    public class TesisService : ITesisService
    {
        private readonly ApplicationDbContext _context;

        public TesisService(ApplicationDbContext context)
        {
            _context = context;
        }

        private const string EstadoNoDefinido = "N/D";
        private const string EstadoSustentada = "Sustentada";

        private static string NormalizarEstado(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado)) return EstadoNoDefinido;
            string e = estado.Trim();
            if (string.Equals(e, EstadoNoDefinido, StringComparison.OrdinalIgnoreCase)) return EstadoNoDefinido;
            if (string.Equals(e, EstadoSustentada, StringComparison.OrdinalIgnoreCase)) return EstadoSustentada;
            if (string.Equals(e, "Pendiente", StringComparison.OrdinalIgnoreCase)) return "Pendiente";
            return e;
        }

        private static (string Estado, DateTime? Fecha) AlinearSustentacion(string? estado, DateTime? fecha)
        {
            string estadoNormalizado = NormalizarEstado(estado);
            DateTime? fechaNormalizada = fecha?.Date;

            if (fechaNormalizada.HasValue && estadoNormalizado != EstadoSustentada)
                estadoNormalizado = EstadoSustentada;

            return (estadoNormalizado, fechaNormalizada);
        }

        private static void ValidarCoherenciaFechas(DateTime? fechaEmision, DateTime? fechaSustentacion)
        {
            if (fechaEmision.HasValue && fechaSustentacion.HasValue &&
                fechaSustentacion.Value.Date < fechaEmision.Value.Date)
            {
                throw new Exception("La fecha de sustentación no puede ser anterior a la fecha de emisión de la resolución.");
            }
        }

        private static string PatronLike(string texto) =>
            "%" + texto.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

        private static string EscaparCsv(string? valor)
        {
            if (string.IsNullOrEmpty(valor)) return "";
            string limpio = valor.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ");
            if (limpio.Contains(';') || limpio.Contains('"'))
            {
                return "\"" + limpio.Replace("\"", "\"\"") + "\"";
            }
            return limpio;
        }

        private IQueryable<Resolucion> ConstruirQueryResolucionesFiltradas(
            string? filtroResolucion,
            int? anio,
            int? tipoTramite,
            string? estadoSustentacion)
        {
            var query = _context.Resoluciones
                .AsNoTracking()
                .Include(r => r.Tesis!)
                    .ThenInclude(t => t.Modalidad)
                .Include(r => r.Tesis!)
                    .ThenInclude(t => t.Sede)
                .AsSplitQuery()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtroResolucion))
            {
                var palabras = filtroResolucion.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var palabra in palabras)
                {
                    string patron = PatronLike(palabra);

                    var tesisDeAlumno = from te in _context.TesisEstudiantes
                                        join e in _context.Estudiantes on te.IdEstudiante equals e.IdEstudiante
                                        where EF.Functions.ILike(
                                            ApplicationDbContext.Unaccent(e.Apellidos + " " + e.Nombres),
                                            ApplicationDbContext.Unaccent(patron))
                                        select te.IdTesis;

                    var resDeDocente = from rd in _context.ResolucionDocenteCargos
                                       join d in _context.Docentes on rd.IdDocente equals d.IdDocente
                                       where EF.Functions.ILike(
                                           ApplicationDbContext.Unaccent(d.Apellidos + " " + d.Nombres),
                                           ApplicationDbContext.Unaccent(patron))
                                       select rd.IdResolucion;

                    query = query.Where(r =>
                        EF.Functions.ILike(r.NumeroResolucion, patron)
                        || (r.Tesis != null && EF.Functions.ILike(
                            ApplicationDbContext.Unaccent(r.Tesis.Titulo),
                            ApplicationDbContext.Unaccent(patron)))
                        || (r.IdTesis.HasValue && tesisDeAlumno.Contains(r.IdTesis.Value))
                        || resDeDocente.Contains(r.IdDocumento));
                }
            }

            if (anio.HasValue && anio.Value > 0)
            {
                query = query.Where(r => r.FechaEmision.HasValue && r.FechaEmision.Value.Year == anio.Value);
            }

            if (tipoTramite.HasValue && (tipoTramite.Value == 1 || tipoTramite.Value == 2))
            {
                query = query.Where(r => r.IdTipoTramite == tipoTramite.Value);
            }

            if (!string.IsNullOrWhiteSpace(estadoSustentacion))
            {
                string est = estadoSustentacion.Trim();
                if (string.Equals(est, EstadoNoDefinido, StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(r => r.Tesis == null
                        || string.IsNullOrWhiteSpace(r.Tesis.EstadoSustentacion)
                        || r.Tesis.EstadoSustentacion == EstadoNoDefinido);
                }
                else
                {
                    query = query.Where(r => r.Tesis != null && r.Tesis.EstadoSustentacion == est);
                }
            }

            return query;
        }

        private async Task<(string Estado, DateTime? Fecha)> ResolverSustentacionAsync(string tituloNormalizado, string? estadoDto, DateTime? fechaDto)
        {
            string estado = NormalizarEstado(estadoDto);
            DateTime? fecha = fechaDto?.Date;

            if (estado == EstadoNoDefinido && fecha == null)
            {
                var previo = await _context.Tesis.AsNoTracking()
                    .Where(t => t.Titulo == tituloNormalizado
                                && (t.FechaSustentacion != null
                                    || (t.EstadoSustentacion != null && t.EstadoSustentacion != EstadoNoDefinido && t.EstadoSustentacion != "")))
                    .OrderByDescending(t => t.IdTesis)
                    .Select(t => new { t.EstadoSustentacion, t.FechaSustentacion })
                    .FirstOrDefaultAsync();

                if (previo != null)
                {
                    estado = NormalizarEstado(previo.EstadoSustentacion);
                    fecha = previo.FechaSustentacion;
                }
            }

            return AlinearSustentacion(estado, fecha);
        }

        private async Task PropagarSustentacionAsync(string titulo, int idTesisExcluida, string estado, DateTime? fecha)
        {
            var hermanas = _context.Tesis.Where(t => t.Titulo == titulo && t.IdTesis != idTesisExcluida);

            if (fecha.HasValue)
            {
                int anio = fecha.Value.Year;
                await hermanas.ExecuteUpdateAsync(set => set
                    .SetProperty(t => t.EstadoSustentacion, estado)
                    .SetProperty(t => t.FechaSustentacion, fecha)
                    .SetProperty(t => t.AnioSustentacion, anio));
            }
            else
            {
                await hermanas.ExecuteUpdateAsync(set => set
                    .SetProperty(t => t.EstadoSustentacion, estado)
                    .SetProperty(t => t.FechaSustentacion, (DateTime?)null));
            }
        }

        public async Task<Dictionary<int, string>> ObtenerAlumnosPorTesisAsync(IEnumerable<int> idsTesis)
        {
            var ids = idsTesis.Distinct().ToList();
            if (ids.Count == 0) return new Dictionary<int, string>();

            var filas = await (from te in _context.TesisEstudiantes.AsNoTracking()
                               join e in _context.Estudiantes.AsNoTracking() on te.IdEstudiante equals e.IdEstudiante
                               where ids.Contains(te.IdTesis)
                               orderby e.Apellidos, e.Nombres
                               select new { te.IdTesis, e.Apellidos, e.Nombres })
                              .ToListAsync();

            return filas
                .GroupBy(f => f.IdTesis)
                .ToDictionary(g => g.Key, g => string.Join("; ", g.Select(f => $"{f.Apellidos.ToUpper()}, {f.Nombres}")));
        }

        public string NormalizarTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo)) return string.Empty;

            string resultado = Regex.Replace(titulo.Trim(), @"\s+", " ").ToUpper();
            return resultado.Replace("2 JEQUETEPEQUE", "VALLE JEQUETEPEQUE");
        }

        public async Task RegistrarDocumentoAsync(RegistroDocumentoDto dto)
        {
            ValidarCoherenciaFechas(dto.FechaEmision, dto.FechaSustentacion);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                string tituloLimpio = NormalizarTitulo(dto.TituloTesis);

                if (dto.IdTipoTramite == 2 && dto.AsesorEsVocalPre2024)
                {
                    if (dto.IdDocenteVocal.HasValue)
                        dto.IdDocenteAsesor = dto.IdDocenteVocal.Value;
                    else if (dto.IdDocenteAsesor.HasValue)
                        dto.IdDocenteVocal = dto.IdDocenteAsesor.Value;
                }

                var (estadoSust, fechaSust) = await ResolverSustentacionAsync(tituloLimpio, dto.EstadoSustentacion, dto.FechaSustentacion);

                var tesis = new Tesis
                {
                    Titulo = tituloLimpio,
                    IdModalidad = dto.IdModalidad ?? 2,
                    IdSede = dto.IdSede ?? 1,
                    EstadoSustentacion = estadoSust,
                    FechaSustentacion = fechaSust
                };
                if (fechaSust.HasValue) tesis.AnioSustentacion = fechaSust.Value.Year;

                _context.Tesis.Add(tesis);
                await _context.SaveChangesAsync();

                if (estadoSust != EstadoNoDefinido || fechaSust.HasValue)
                    await PropagarSustentacionAsync(tituloLimpio, tesis.IdTesis, estadoSust, fechaSust);

                if (dto.Estudiantes != null && dto.Estudiantes.Count > 0)
                {
                    foreach (var estDto in dto.Estudiantes)
                    {
                        if (string.IsNullOrWhiteSpace(estDto.Nombres) || string.IsNullOrWhiteSpace(estDto.Apellidos))
                            continue;

                        string nomTrim = estDto.Nombres.Trim();
                        string apeTrim = estDto.Apellidos.Trim();

                        var estudiante = await _context.Estudiantes
                            .FirstOrDefaultAsync(e => e.Nombres == nomTrim && e.Apellidos == apeTrim);

                        if (estudiante == null)
                        {
                            estudiante = new Estudiante
                            {
                                Nombres = nomTrim,
                                Apellidos = apeTrim
                            };
                            _context.Estudiantes.Add(estudiante);
                            await _context.SaveChangesAsync();
                        }

                        _context.TesisEstudiantes.Add(new TesisEstudiante
                        {
                            IdTesis = tesis.IdTesis,
                            IdEstudiante = estudiante.IdEstudiante
                        });
                    }
                }

                var resolucion = new Resolucion
                {
                    NumeroResolucion = dto.NumeroResolucion?.Trim() ?? string.Empty,
                    FechaEmision = dto.FechaEmision,
                    IdTipoResolucion = dto.IdTipoResolucion,
                    IdTipoTramite = dto.IdTipoTramite,
                    IdTesis = tesis.IdTesis
                };

                _context.Resoluciones.Add(resolucion);
                await _context.SaveChangesAsync();

                if (dto.IdDocenteAsesor.HasValue)
                {
                    _context.ResolucionDocenteCargos.Add(new ResolucionDocenteCargo { IdResolucion = resolucion.IdDocumento, IdDocente = dto.IdDocenteAsesor.Value, IdCargo = 1 });
                }

                if (dto.IdTipoTramite == 2)
                {
                    if (dto.IdDocentePresidente.HasValue)
                    {
                        _context.ResolucionDocenteCargos.Add(new ResolucionDocenteCargo { IdResolucion = resolucion.IdDocumento, IdDocente = dto.IdDocentePresidente.Value, IdCargo = 2 });
                    }
                    if (dto.IdDocenteSecretario.HasValue)
                    {
                        _context.ResolucionDocenteCargos.Add(new ResolucionDocenteCargo { IdResolucion = resolucion.IdDocumento, IdDocente = dto.IdDocenteSecretario.Value, IdCargo = 3 });
                    }
                    if (dto.IdDocenteVocal.HasValue)
                    {
                        _context.ResolucionDocenteCargos.Add(new ResolucionDocenteCargo { IdResolucion = resolucion.IdDocumento, IdDocente = dto.IdDocenteVocal.Value, IdCargo = 4 });
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task EditarDocumentoAsync(RegistroDocumentoDto dto)
        {
            ValidarCoherenciaFechas(dto.FechaEmision, dto.FechaSustentacion);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var resolucionExistente = await _context.Resoluciones
                    .Include(r => r.Tesis)
                    .FirstOrDefaultAsync(r => r.IdDocumento == dto.IdDocumento);

                if (resolucionExistente == null)
                {
                    throw new Exception("El documento a editar no existe.");
                }

                string nuevoNumRes = dto.NumeroResolucion?.Trim() ?? string.Empty;
                if (resolucionExistente.NumeroResolucion != nuevoNumRes)
                {
                    bool existeDuplicado = await _context.Resoluciones
                        .AnyAsync(r => r.NumeroResolucion == nuevoNumRes && r.IdDocumento != dto.IdDocumento);

                    if (existeDuplicado)
                    {
                        throw new Exception($"Ya existe otra resolución registrada con el número '{nuevoNumRes}'.");
                    }
                }

                if (dto.IdTipoTramite == 2 && dto.AsesorEsVocalPre2024)
                {
                    if (dto.IdDocenteVocal.HasValue)
                        dto.IdDocenteAsesor = dto.IdDocenteVocal.Value;
                    else if (dto.IdDocenteAsesor.HasValue)
                        dto.IdDocenteVocal = dto.IdDocenteAsesor.Value;
                }

                resolucionExistente.NumeroResolucion = nuevoNumRes;
                resolucionExistente.FechaEmision = dto.FechaEmision;
                resolucionExistente.IdTipoResolucion = dto.IdTipoResolucion;
                resolucionExistente.IdTipoTramite = dto.IdTipoTramite;

                if (resolucionExistente.Tesis != null)
                {
                    string tituloLimpio = NormalizarTitulo(dto.TituloTesis);
                    resolucionExistente.Tesis.Titulo = tituloLimpio;

                    if (dto.IdModalidad.HasValue) resolucionExistente.Tesis.IdModalidad = dto.IdModalidad.Value;
                    if (dto.IdSede.HasValue) resolucionExistente.Tesis.IdSede = dto.IdSede.Value;

                    var (estadoSust, fechaSust) = AlinearSustentacion(dto.EstadoSustentacion, dto.FechaSustentacion);
                    resolucionExistente.Tesis.EstadoSustentacion = estadoSust;
                    resolucionExistente.Tesis.FechaSustentacion = fechaSust;
                    if (fechaSust.HasValue)
                        resolucionExistente.Tesis.AnioSustentacion = fechaSust.Value.Year;

                    var idsTesisHermanas = await _context.Tesis
                        .Where(t => t.Titulo == tituloLimpio || t.IdTesis == resolucionExistente.Tesis.IdTesis)
                        .Select(t => t.IdTesis)
                        .ToListAsync();

                    await _context.TesisEstudiantes
                        .Where(te => idsTesisHermanas.Contains(te.IdTesis))
                        .ExecuteDeleteAsync();

                    if (dto.Estudiantes != null && dto.Estudiantes.Count > 0)
                    {
                        var idsEstudiantesValidos = new List<int>();

                        foreach (var estDto in dto.Estudiantes)
                        {
                            if (string.IsNullOrWhiteSpace(estDto.Nombres) || string.IsNullOrWhiteSpace(estDto.Apellidos))
                                continue;

                            string nomTrim = estDto.Nombres.Trim();
                            string apeTrim = estDto.Apellidos.Trim();

                            Estudiante? estudiante = null;

                            if (estDto.IdEstudiante > 0)
                            {
                                estudiante = await _context.Estudiantes
                                    .FirstOrDefaultAsync(e => e.IdEstudiante == estDto.IdEstudiante);
                            }

                            if (estudiante == null)
                            {
                                estudiante = await _context.Estudiantes
                                    .FirstOrDefaultAsync(e => e.Nombres == nomTrim && e.Apellidos == apeTrim);
                            }

                            if (estudiante == null)
                            {
                                estudiante = new Estudiante
                                {
                                    Nombres = nomTrim,
                                    Apellidos = apeTrim
                                };
                                _context.Estudiantes.Add(estudiante);
                                await _context.SaveChangesAsync();
                            }

                            if (!idsEstudiantesValidos.Contains(estudiante.IdEstudiante))
                            {
                                idsEstudiantesValidos.Add(estudiante.IdEstudiante);
                            }
                        }

                        foreach (var idTesis in idsTesisHermanas)
                        {
                            foreach (var idEst in idsEstudiantesValidos)
                            {
                                _context.TesisEstudiantes.Add(new TesisEstudiante
                                {
                                    IdTesis = idTesis,
                                    IdEstudiante = idEst
                                });
                            }
                        }
                    }
                }

                await _context.ResolucionDocenteCargos
                    .Where(rc => rc.IdResolucion == dto.IdDocumento)
                    .ExecuteDeleteAsync();

                if (dto.IdDocenteAsesor.HasValue)
                {
                    _context.ResolucionDocenteCargos.Add(new ResolucionDocenteCargo { IdResolucion = resolucionExistente.IdDocumento, IdDocente = dto.IdDocenteAsesor.Value, IdCargo = 1 });
                }

                if (dto.IdTipoTramite == 2)
                {
                    if (dto.IdDocentePresidente.HasValue)
                    {
                        _context.ResolucionDocenteCargos.Add(new ResolucionDocenteCargo { IdResolucion = resolucionExistente.IdDocumento, IdDocente = dto.IdDocentePresidente.Value, IdCargo = 2 });
                    }
                    if (dto.IdDocenteSecretario.HasValue)
                    {
                        _context.ResolucionDocenteCargos.Add(new ResolucionDocenteCargo { IdResolucion = resolucionExistente.IdDocumento, IdDocente = dto.IdDocenteSecretario.Value, IdCargo = 3 });
                    }
                    if (dto.IdDocenteVocal.HasValue)
                    {
                        _context.ResolucionDocenteCargos.Add(new ResolucionDocenteCargo { IdResolucion = resolucionExistente.IdDocumento, IdDocente = dto.IdDocenteVocal.Value, IdCargo = 4 });
                    }
                }

                await _context.SaveChangesAsync();

                if (resolucionExistente.Tesis != null)
                {
                    await PropagarSustentacionAsync(
                        resolucionExistente.Tesis.Titulo,
                        resolucionExistente.Tesis.IdTesis,
                        resolucionExistente.Tesis.EstadoSustentacion ?? EstadoNoDefinido,
                        resolucionExistente.Tesis.FechaSustentacion);
                }
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Resolucion>> ObtenerResolucionesIndexAsync()
        {
            return await _context.Resoluciones
                .AsNoTracking()
                .Include(r => r.Tesis!)
                    .ThenInclude(t => t.Modalidad)
                .Include(r => r.Tesis!)
                    .ThenInclude(t => t.Sede)
                .AsSplitQuery()
                .OrderByDescending(r => r.IdDocumento)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Resolucion> Resoluciones, int TotalPaginas)> ObtenerResolucionesPaginadasAsync(
            string? filtroResolucion,
            int? anio,
            int pagina,
            int registrosPorPagina = 10)
        {
            var (resoluciones, totalPaginas, _) = await ObtenerResolucionesPaginadasAsync(
                filtroResolucion, anio, null, null, pagina, registrosPorPagina);
            return (resoluciones, totalPaginas);
        }

        public async Task<(IEnumerable<Resolucion> Resoluciones, int TotalPaginas, int TotalRegistros)> ObtenerResolucionesPaginadasAsync(
            string? filtroResolucion,
            int? anio,
            int? tipoTramite,
            string? estadoSustentacion,
            int pagina,
            int registrosPorPagina = 10)
        {
            var query = ConstruirQueryResolucionesFiltradas(filtroResolucion, anio, tipoTramite, estadoSustentacion);

            int totalRegistros = await query.CountAsync();
            int totalPaginas = (int)Math.Ceiling(totalRegistros / (double)registrosPorPagina);
            if (totalPaginas == 0) totalPaginas = 1;

            var resoluciones = await query
                .OrderByDescending(r => r.IdDocumento)
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToListAsync();

            return (resoluciones, totalPaginas, totalRegistros);
        }

        public async Task<byte[]> ExportarResolucionesCsvAsync(
            string? filtroResolucion,
            int? anio,
            int? tipoTramite,
            string? estadoSustentacion)
        {
            var query = ConstruirQueryResolucionesFiltradas(filtroResolucion, anio, tipoTramite, estadoSustentacion);

            var lista = await query
                .OrderByDescending(r => r.IdDocumento)
                .ToListAsync();

            var idsTesis = lista.Where(r => r.IdTesis.HasValue).Select(r => r.IdTesis!.Value).Distinct().ToList();
            var alumnosPorTesis = await ObtenerAlumnosPorTesisAsync(idsTesis);

            var idsRes = lista.Select(r => r.IdDocumento).ToList();
            var cargos = await (from rd in _context.ResolucionDocenteCargos.AsNoTracking()
                                join d in _context.Docentes.AsNoTracking() on rd.IdDocente equals d.IdDocente
                                where idsRes.Contains(rd.IdResolucion)
                                select new
                                {
                                    rd.IdResolucion,
                                    rd.IdCargo,
                                    NombreCompleto = $"{d.Apellidos.ToUpper()}, {d.Nombres}"
                                })
                               .ToListAsync();

            var cargosPorRes = cargos
                .GroupBy(c => c.IdResolucion)
                .ToDictionary(g => g.Key, g => g.ToList());

            var sb = new StringBuilder();
            sb.AppendLine("N° Resolución;Tipo Resolución;Tipo Trámite;Fecha Emisión;Título de Tesis;Modalidad;Sede;Estudiantes;Asesor;Presidente;Secretario;Vocal;Estado Sustentación;Fecha Sustentación");

            foreach (var r in lista)
            {
                string tipoRes = r.IdTipoResolucion == 1 ? "Resolución Directoral (EPInf)" : "Resolución de Decanato (FCFYM-Dec.)";
                string tramite = r.IdTipoTramite == 1 ? "Nombramiento de Asesor" : "Nombramiento de Jurado";
                string fechaEmision = r.FechaEmision?.ToString("dd/MM/yyyy") ?? "";
                string titulo = r.Tesis?.Titulo ?? "";
                string modalidad = r.Tesis?.Modalidad?.Nombre ?? "";
                string sede = r.Tesis?.Sede?.NombreSede ?? "";
                string estudiantes = (r.IdTesis.HasValue && alumnosPorTesis.TryGetValue(r.IdTesis.Value, out var al)) ? al : "";

                string asesor = "", presidente = "", secretario = "", vocal = "";
                if (cargosPorRes.TryGetValue(r.IdDocumento, out var listaCargos))
                {
                    asesor = listaCargos.FirstOrDefault(c => c.IdCargo == 1)?.NombreCompleto ?? "";
                    presidente = listaCargos.FirstOrDefault(c => c.IdCargo == 2)?.NombreCompleto ?? "";
                    secretario = listaCargos.FirstOrDefault(c => c.IdCargo == 3)?.NombreCompleto ?? "";
                    vocal = listaCargos.FirstOrDefault(c => c.IdCargo == 4)?.NombreCompleto ?? "";

                    if (r.IdTipoTramite == 2 && string.IsNullOrEmpty(asesor) && !string.IsNullOrEmpty(vocal))
                    {
                        asesor = vocal;
                    }
                }

                string estadoSust = NormalizarEstado(r.Tesis?.EstadoSustentacion);
                string fechaSust = r.Tesis?.FechaSustentacion?.ToString("dd/MM/yyyy") ?? "";

                sb.AppendLine(string.Join(";", new[]
                {
                    EscaparCsv(r.NumeroResolucion),
                    EscaparCsv(tipoRes),
                    EscaparCsv(tramite),
                    EscaparCsv(fechaEmision),
                    EscaparCsv(titulo),
                    EscaparCsv(modalidad),
                    EscaparCsv(sede),
                    EscaparCsv(estudiantes),
                    EscaparCsv(asesor),
                    EscaparCsv(presidente),
                    EscaparCsv(secretario),
                    EscaparCsv(vocal),
                    EscaparCsv(estadoSust),
                    EscaparCsv(fechaSust)
                }));
            }

            var preamble = Encoding.UTF8.GetPreamble();
            var contentBytes = Encoding.UTF8.GetBytes(sb.ToString());
            var result = new byte[preamble.Length + contentBytes.Length];
            Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
            Buffer.BlockCopy(contentBytes, 0, result, preamble.Length, contentBytes.Length);
            return result;
        }

        public async Task<IEnumerable<object>> ObtenerSedesAsync()
        {
            return await _context.Sedes
                .AsNoTracking()
                .Select(s => new { id = s.IdSede, nombre = s.NombreSede })
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> ObtenerModalidadesAsync()
        {
            return await _context.Modalidades
                .AsNoTracking()
                .Select(m => new { id = m.IdModalidad, nombre = m.Nombre })
                .ToListAsync();
        }

        public Task<IEnumerable<object>> ObtenerDocentesAsync()
        {
            return Task.FromResult<IEnumerable<object>>(Enumerable.Empty<object>());
        }

        public async Task<IEnumerable<object>> BuscarDocentesPorNombreAsync(string filtro)
        {
            var query = _context.Docentes.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string patron = PatronLike(filtro.Trim());
                query = query.Where(d =>
                    EF.Functions.ILike(ApplicationDbContext.Unaccent(d.Nombres), ApplicationDbContext.Unaccent(patron)) ||
                    EF.Functions.ILike(ApplicationDbContext.Unaccent(d.Apellidos), ApplicationDbContext.Unaccent(patron)));
            }

            return await query
                .OrderBy(d => d.Apellidos)
                .ThenBy(d => d.Nombres)
                .Take(50)
                .Select(d => new
                {
                    id = d.IdDocente,
                    text = $"{d.Apellidos.ToUpper()}, {d.Nombres}"
                })
                .ToListAsync();
        }

        public async Task<object> ValidarEstudiantePorNombreAsync(string nombres, string apellidos)
        {
            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
                return new { existe = false };

            string nomLimpio = nombres.Trim();
            string apeLimpio = apellidos.Trim();

            var estudiante = await _context.Estudiantes
                .AsNoTracking()
                .FirstOrDefaultAsync(e =>
                    EF.Functions.ILike(ApplicationDbContext.Unaccent(e.Nombres), ApplicationDbContext.Unaccent(nomLimpio)) &&
                    EF.Functions.ILike(ApplicationDbContext.Unaccent(e.Apellidos), ApplicationDbContext.Unaccent(apeLimpio)));

            if (estudiante == null)
            {
                return new { existe = false };
            }

            return new
            {
                existe = true,
                conflicto = false,
                idEstudiante = estudiante.IdEstudiante,
                nombres = estudiante.Nombres,
                apellidos = estudiante.Apellidos
            };
        }

        public async Task<IEnumerable<object>> BuscarResolucionesModalAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return new List<object>();

            string patron = PatronLike(term.Trim());

            return await _context.Resoluciones
                .AsNoTracking()
                .Include(d => d.Tesis)
                .Where(d => EF.Functions.ILike(d.NumeroResolucion, patron) ||
                            (d.Tesis != null && EF.Functions.ILike(
                                ApplicationDbContext.Unaccent(d.Tesis.Titulo),
                                ApplicationDbContext.Unaccent(patron))))
                .OrderByDescending(d => d.IdDocumento)
                .Take(10)
                .Select(d => new
                {
                    idDocumento = d.IdDocumento,
                    numeroResolucion = d.NumeroResolucion,
                    tituloTesis = d.Tesis != null ? d.Tesis.Titulo : "(Sin Tesis Registrada)",
                    fechaEmision = d.FechaEmision.HasValue ? d.FechaEmision.Value.ToString("dd/MM/yyyy") : "Sin fecha"
                })
                .ToListAsync();
        }

        public string ComponerNumeroResolucion(string? numero, DateTime fechaEmision, int idTipoResolucion) =>
            NumeroResolucionHelper.Componer(numero, idTipoResolucion, fechaEmision);

        public async Task<IEnumerable<object>> BuscarTesisPorTituloAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return new List<object>();

            var palabras = term.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var query = _context.Tesis.AsNoTracking().AsQueryable();
            foreach (var palabra in palabras)
            {
                string patron = PatronLike(palabra);
                query = query.Where(t => EF.Functions.ILike(
                    ApplicationDbContext.Unaccent(t.Titulo),
                    ApplicationDbContext.Unaccent(patron)));
            }

            var titulos = await query
                .GroupBy(t => t.Titulo)
                .Select(g => new { Titulo = g.Key, UltimoId = g.Max(x => x.IdTesis) })
                .OrderByDescending(x => x.UltimoId)
                .Take(8)
                .ToListAsync();

            if (titulos.Count == 0) return new List<object>();

            var listaTitulos = titulos.Select(x => x.Titulo).ToList();

            var tesisRows = await _context.Tesis.AsNoTracking()
                .Where(t => listaTitulos.Contains(t.Titulo))
                .Select(t => new { t.IdTesis, t.Titulo, t.IdModalidad, t.IdSede, t.EstadoSustentacion, t.FechaSustentacion })
                .ToListAsync();
            var idsTesis = tesisRows.Select(t => t.IdTesis).ToList();

            var resoluciones = await _context.Resoluciones.AsNoTracking()
                .Where(r => r.IdTesis.HasValue && idsTesis.Contains(r.IdTesis.Value))
                .Select(r => new { r.IdDocumento, r.IdTesis, r.NumeroResolucion, r.FechaEmision, r.IdTipoTramite })
                .ToListAsync();
            var idsRes = resoluciones.Select(r => r.IdDocumento).ToList();

            var asesores = await (from rd in _context.ResolucionDocenteCargos.AsNoTracking()
                                  join d in _context.Docentes.AsNoTracking() on rd.IdDocente equals d.IdDocente
                                  where idsRes.Contains(rd.IdResolucion) && rd.IdCargo == 1
                                  select new { rd.IdResolucion, rd.IdDocente, d.Nombres, d.Apellidos })
                                 .ToListAsync();

            var estudiantes = await (from te in _context.TesisEstudiantes.AsNoTracking()
                                     join e in _context.Estudiantes.AsNoTracking() on te.IdEstudiante equals e.IdEstudiante
                                     where idsTesis.Contains(te.IdTesis)
                                     select new { te.IdTesis, e.IdEstudiante, e.Nombres, e.Apellidos })
                                    .ToListAsync();

            var resultado = new List<object>();
            foreach (var t in titulos)
            {
                var tesisDelTitulo = tesisRows.Where(x => x.Titulo == t.Titulo).ToList();
                var ids = tesisDelTitulo.Select(x => x.IdTesis).ToHashSet();
                var ultima = tesisDelTitulo.OrderByDescending(x => x.IdTesis).First();

                var sust = tesisDelTitulo
                    .Where(x => x.FechaSustentacion != null
                                || (!string.IsNullOrWhiteSpace(x.EstadoSustentacion) && x.EstadoSustentacion != EstadoNoDefinido))
                    .OrderByDescending(x => x.IdTesis)
                    .FirstOrDefault();

                var resDelTitulo = resoluciones
                    .Where(r => r.IdTesis.HasValue && ids.Contains(r.IdTesis.Value))
                    .OrderBy(r => r.FechaEmision).ThenBy(r => r.IdDocumento)
                    .ToList();

                var asesor = Enumerable.Reverse(resDelTitulo)
                    .Select(r => asesores.FirstOrDefault(a => a.IdResolucion == r.IdDocumento))
                    .FirstOrDefault(a => a != null);

                var alumnos = estudiantes
                    .Where(e => ids.Contains(e.IdTesis))
                    .GroupBy(e => e.IdEstudiante)
                    .Select(g => g.First())
                    .OrderBy(e => e.Apellidos).ThenBy(e => e.Nombres)
                    .Select(e => new { nombres = e.Nombres, apellidos = e.Apellidos })
                    .ToList();

                resultado.Add(new
                {
                    titulo = t.Titulo,
                    idModalidad = ultima.IdModalidad,
                    idSede = ultima.IdSede,
                    estadoSustentacion = sust?.EstadoSustentacion,
                    fechaSustentacion = sust?.FechaSustentacion?.ToString("yyyy-MM-dd"),
                    estudiantes = alumnos,
                    asesor = asesor == null
                        ? (object?)null
                        : new { id = asesor.IdDocente, text = $"{asesor.Apellidos.ToUpper()}, {asesor.Nombres}" },
                    resoluciones = resDelTitulo
                        .Select(r => (r.IdTipoTramite == 1 ? "Asesor" : "Jurado") + ": " + r.NumeroResolucion)
                        .ToList()
                });
            }

            return resultado;
        }

        public async Task<RegistroDocumentoDto?> ObtenerDocumentoPorIdAsync(int id)
        {
            var doc = await _context.Resoluciones
                .AsNoTracking()
                .Include(d => d.Tesis)
                .FirstOrDefaultAsync(d => d.IdDocumento == id);

            if (doc == null) return null;

            List<EstudianteInputDto> estudiantesDto = new List<EstudianteInputDto>();

            if (doc.IdTesis.HasValue && doc.IdTesis.Value > 0)
            {
                int tesisId = doc.IdTesis.Value;
                estudiantesDto = await (from te in _context.TesisEstudiantes.AsNoTracking()
                                        join e in _context.Estudiantes.AsNoTracking() on te.IdEstudiante equals e.IdEstudiante
                                        where te.IdTesis == tesisId
                                        select new EstudianteInputDto
                                        {
                                            IdEstudiante = e.IdEstudiante,
                                            Nombres = e.Nombres,
                                            Apellidos = e.Apellidos
                                        }).ToListAsync();
            }

            var docentesCargos = await _context.ResolucionDocenteCargos
                .AsNoTracking()
                .Where(rd => rd.IdResolucion == id)
                .ToListAsync();

            int? asesorId = docentesCargos.FirstOrDefault(d => d.IdCargo == 1)?.IdDocente;
            int? presidenteId = docentesCargos.FirstOrDefault(d => d.IdCargo == 2)?.IdDocente;
            int? secretarioId = docentesCargos.FirstOrDefault(d => d.IdCargo == 3)?.IdDocente;
            int? vocalId = docentesCargos.FirstOrDefault(d => d.IdCargo == 4)?.IdDocente;

            bool sinAsesorSeparado = doc.IdTipoTramite == 2
                && !asesorId.HasValue
                && vocalId.HasValue;

            bool asesorEsVocal = doc.IdTipoTramite == 2
                && ((asesorId.HasValue && vocalId.HasValue && asesorId.Value == vocalId.Value)
                    || sinAsesorSeparado);

            if (asesorEsVocal && !asesorId.HasValue && vocalId.HasValue)
            {
                asesorId = vocalId;
            }

            return new RegistroDocumentoDto
            {
                IdDocumento = doc.IdDocumento,
                IdTipoResolucion = doc.IdTipoResolucion,
                IdTipoTramite = doc.IdTipoTramite,
                IdModalidad = doc.Tesis?.IdModalidad,
                IdSede = doc.Tesis?.IdSede,
                EstadoSustentacion = NormalizarEstado(doc.Tesis?.EstadoSustentacion),
                FechaSustentacion = doc.Tesis?.FechaSustentacion,
                NumeroResolucion = doc.NumeroResolucion,
                FechaEmision = doc.FechaEmision,
                TituloTesis = doc.Tesis?.Titulo ?? string.Empty,
                AsesorEsVocalPre2024 = asesorEsVocal,
                IdDocenteAsesor = asesorId,
                IdDocentePresidente = presidenteId,
                IdDocenteSecretario = secretarioId,
                IdDocenteVocal = vocalId,
                Estudiantes = estudiantesDto
            };
        }
    }
}