using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SistemaTesis.Models;
using SistemaTesis.Models.DTOs;

namespace SistemaTesis.Services
{
    public interface ITesisService
    {
        Task<Dictionary<int, string>> ObtenerAlumnosPorTesisAsync(IEnumerable<int> idsTesis);
        string NormalizarTitulo(string titulo);
        Task RegistrarDocumentoAsync(RegistroDocumentoDto dto);
        Task EditarDocumentoAsync(RegistroDocumentoDto dto);
        Task<List<Resolucion>> ObtenerResolucionesIndexAsync();
        Task<(IEnumerable<Resolucion> Resoluciones, int TotalPaginas)> ObtenerResolucionesPaginadasAsync(
            string? filtroResolucion,
            int? anio,
            int pagina,
            int registrosPorPagina = 10);
        Task<(IEnumerable<Resolucion> Resoluciones, int TotalPaginas, int TotalRegistros)> ObtenerResolucionesPaginadasAsync(
            string? filtroResolucion,
            int? anio,
            int? tipoTramite,
            string? estadoSustentacion,
            int pagina,
            int registrosPorPagina = 10);
        Task<byte[]> ExportarResolucionesCsvAsync(
            string? filtroResolucion,
            int? anio,
            int? tipoTramite,
            string? estadoSustentacion);
        Task<IEnumerable<object>> ObtenerSedesAsync();
        Task<IEnumerable<object>> ObtenerModalidadesAsync();
        Task<IEnumerable<object>> ObtenerDocentesAsync();
        Task<IEnumerable<object>> BuscarDocentesPorNombreAsync(string filtro);
        Task<object> ValidarEstudiantePorNombreAsync(string nombres, string apellidos);
        Task<IEnumerable<object>> BuscarResolucionesModalAsync(string term);
        string ComponerNumeroResolucion(string? numero, DateTime fechaEmision, int idTipoResolucion);
        Task<IEnumerable<object>> BuscarTesisPorTituloAsync(string term);
        Task<RegistroDocumentoDto?> ObtenerDocumentoPorIdAsync(int id);
    }
}