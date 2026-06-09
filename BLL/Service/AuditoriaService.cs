using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services;

public class AuditoriaService : IAuditoriaService
{
    private readonly IHistorialParametroDAO _historialParametroDAO;
    private readonly IHistorialDescuentoProductoDAO _historialDescuentoDAO;
    private readonly IAjusteInventarioDAO _ajusteInventarioDAO;

    public AuditoriaService(
        IHistorialParametroDAO historialParametroDAO,
        IHistorialDescuentoProductoDAO historialDescuentoDAO,
        IAjusteInventarioDAO ajusteInventarioDAO)
    {
        _historialParametroDAO = historialParametroDAO;
        _historialDescuentoDAO = historialDescuentoDAO;
        _ajusteInventarioDAO = ajusteInventarioDAO;
    }

    public ResultadoOperacion ObtenerHistorialParametros(string clave)
    {
        try
        {
            var historial = _historialParametroDAO.ObtenerPorParametro(clave);

            if (historial == null || historial.Count == 0)
            {
                return ResultadoOperacion.Exito("No hay registros en el historial", new List<object>());
            }

            // Formatear datos para mostrar en el DataGridView
            var datosFormateados = historial.Select(h => new
            {
                Fecha = h.FechaCambio.ToString("dd/MM/yyyy HH:mm:ss"),
                Anterior = h.ValorAnterior,
                Nuevo = h.ValorNuevo,
                Motivo = h.Motivo,
                Usuario = h.IdUsuario == 1 ? "Administrador" : $"Usuario {h.IdUsuario}"
            }).ToList();

            return ResultadoOperacion.Exito("Historial obtenido correctamente", datosFormateados);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo($"Error al obtener historial: {ex.Message}");
        }
    }

    public ResultadoOperacion ObtenerTodoHistorialParametros()
    {
        try
        {
            var historial = _historialParametroDAO.ObtenerTodoHistorial();
            if (historial == null || !historial.Any())
                return ResultadoOperacion.Exito("No hay registros en el historial.", new List<object>());

            var resultado = historial.Select(h => new
            {
                h.FechaCambio,
                ClaveParametro = h.ClaveParametro,
                h.ValorAnterior,
                h.ValorNuevo,
                h.Motivo,
                ModificadoPor = "Sistema" // ✅ Fijo por ahora
            }).ToList();

            return ResultadoOperacion.Exito($"{resultado.Count} registro(s) encontrados.", resultado);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo(ex);
        }
    }

    // Los demás métodos de la interfaz...
    public ResultadoOperacion ObtenerHistorialDescuentos(int productoId)
    {
        try
        {
            var historial = _historialDescuentoDAO.ObtenerPorProducto(productoId);
            return ResultadoOperacion.Exito("Historial obtenido", historial);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo(ex.Message);
        }
    }

    public ResultadoOperacion ObtenerAjustesInventario(int loteId)
    {
        try
        {
            var ajustes = _ajusteInventarioDAO.ObtenerPorLote(loteId);
            return ResultadoOperacion.Exito("Ajustes obtenidos", ajustes);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo(ex.Message);
        }
    }

    public ResultadoOperacion ObtenerHistorialDescuentosProducto(int productoId)
    {
        try
        {
            var historial = _historialDescuentoDAO.ObtenerPorProducto(productoId);

            if (historial == null || historial.Count == 0)
            {
                return ResultadoOperacion.Exito("No hay registros de descuentos para este producto", new List<object>());
            }

            // Formatear datos para mostrar
            var datosFormateados = historial.Select(h => new
            {
                Fecha = h.FechaCambio.ToString("dd/MM/yyyy HH:mm:ss"),
                Producto = h.NombreProducto,
                Codigo = h.CodigoProducto,
                DescuentoAnterior = h.DescuentoAnterior.HasValue ? $"{h.DescuentoAnterior.Value:P0}" : "Ninguno",
                DescuentoNuevo = h.DescuentoNuevo.HasValue ? $"{h.DescuentoNuevo.Value:P0}" : "Eliminado",
                Accion = h.Accion,
                Motivo = h.Motivo,
                Usuario = ObtenerNombreUsuario(h.IdUsuario),
                IP = h.DireccionIP ?? "N/A"
            }).ToList();

            return ResultadoOperacion.Exito("Historial de descuentos obtenido correctamente", datosFormateados);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo($"Error al obtener historial de descuentos: {ex.Message}");
        }
    }

    public ResultadoOperacion ObtenerResumenAuditoria()
    {
        try
        {
            var resumen = new
            {
                Parametros = _historialParametroDAO.ObtenerPorParametro("PORCENTAJE_DESCUENTO_VENCIMIENTO")
                    .Select(h => new
                    {
                        Tipo = "Parámetro",
                        Fecha = h.FechaCambio.ToString("dd/MM/yyyy HH:mm:ss"),
                        h.ValorAnterior,
                        h.ValorNuevo,
                        h.Motivo,
                        Usuario = ObtenerNombreUsuario(h.IdUsuario)
                    }).ToList(),

                DescuentosProducto = _historialDescuentoDAO.ObtenerTodos()
                    .Select(h => new
                    {
                        Tipo = "Descuento Producto",
                        Fecha = h.FechaCambio.ToString("dd/MM/yyyy HH:mm:ss"),
                        Producto = h.NombreProducto,
                        Accion = h.Accion,
                        DescuentoAnterior = h.DescuentoAnterior.HasValue ? $"{h.DescuentoAnterior.Value:P0}" : "Ninguno",
                        DescuentoNuevo = h.DescuentoNuevo.HasValue ? $"{h.DescuentoNuevo.Value:P0}" : "Eliminado",
                        h.Motivo,
                        Usuario = ObtenerNombreUsuario(h.IdUsuario)
                    }).ToList()
            };

            var todosLosRegistros = new List<object>();
            todosLosRegistros.AddRange(resumen.Parametros);
            todosLosRegistros.AddRange(resumen.DescuentosProducto);

            var ordenados = todosLosRegistros.OrderByDescending(r =>
            {
                var prop = r.GetType().GetProperty("Fecha");
                if (prop != null && prop.GetValue(r) is string fechaStr)
                {
                    if (DateTime.TryParse(fechaStr, out DateTime fecha))
                        return fecha;
                }
                return DateTime.MinValue;
            }).ToList();

            return ResultadoOperacion.Exito("Resumen de auditoría obtenido correctamente", ordenados);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo($"Error al obtener resumen de auditoría: {ex.Message}");
        }
    }

    private string ObtenerNombreUsuario(int idUsuario)
    {
        // Por ahora, retorna un formato simple
        // Idealmente deberías consultar la tabla USUARIOS
        return idUsuario == 1 ? "Administrador" : $"Usuario {idUsuario}";
    }
}