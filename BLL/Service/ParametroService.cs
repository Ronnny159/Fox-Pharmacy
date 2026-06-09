using System;
using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity;

namespace BLL.Services;

public class ParametroService : IParametroService
{
    private readonly IParametroSistemaDAO _parametroDAO;
    private readonly IHistorialParametroDAO _historialParametroDAO;
    private readonly IHistorialDescuentoProductoDAO _historialDescuentoDAO;
    private readonly IProductoDAO _productoDAO;

    private const string ClavePorcentajeDescuento = "PORCENTAJE_DESCUENTO_VENCIMIENTO";
    private const string ClaveUmbralAlertaInflacion = "UMBRAL_ALERTA_INFLACION";
    private const string ClaveDiasVentanaCritica = "DIAS_VENTANA_CRITICA";

    private const decimal DefaultPorcentajeDescuento = 0.20m;
    private const decimal DefaultUmbralAlertaInflacion = 5.00m;
    private const int DefaultDiasVentanaCritica = 30;

    public ParametroService(
        IParametroSistemaDAO parametroDAO,
        IHistorialParametroDAO historialParametroDAO,
        IHistorialDescuentoProductoDAO historialDescuentoDAO,
        IProductoDAO productoDAO)
    {
        _parametroDAO = parametroDAO;
        _historialParametroDAO = historialParametroDAO;
        _historialDescuentoDAO = historialDescuentoDAO;
        _productoDAO = productoDAO;
    }

    /// <summary>
    /// Obtiene el porcentaje de descuento por vencimiento
    /// </summary>
    public decimal ObtenerPorcentajeDescuentoVencimiento()
    {
        try
        {
            var parametro = _parametroDAO.ObtenerPorClave(ClavePorcentajeDescuento);
            if (parametro != null && decimal.TryParse(parametro.Valor, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal valor))
                return valor;

            return DefaultPorcentajeDescuento;
        }
        catch
        {
            return DefaultPorcentajeDescuento;
        }
    }

    /// <summary>
    /// Obtiene el umbral de alerta por inflación (porcentaje mínimo para generar alerta)
    /// </summary>
    public decimal ObtenerUmbralAlertaInflacion()
    {
        try
        {
            var parametro = _parametroDAO.ObtenerPorClave(ClaveUmbralAlertaInflacion);
            if (parametro != null && decimal.TryParse(parametro.Valor, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal valor))
                return valor;

            return DefaultUmbralAlertaInflacion;
        }
        catch
        {
            return DefaultUmbralAlertaInflacion;
        }
    }

    /// <summary>
    /// Obtiene los días de ventana crítica (días antes del vencimiento para aplicar descuento)
    /// </summary>
    public int ObtenerDiasVentanaCritica()
    {
        try
        {
            var parametro = _parametroDAO.ObtenerPorClave(ClaveDiasVentanaCritica);
            if (parametro != null && int.TryParse(parametro.Valor, out int valor))
                return valor;

            return DefaultDiasVentanaCritica;
        }
        catch
        {
            return DefaultDiasVentanaCritica;
        }
    }

    /// <summary>
    /// Obtiene cualquier parámetro del sistema por su clave
    /// </summary>
    public string ObtenerParametro(string clave)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(clave))
                return string.Empty;

            var parametro = _parametroDAO.ObtenerPorClave(clave);
            return parametro?.Valor ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Actualiza el descuento general.
    /// ⚠️ IMPORTANTE: El procedimiento almacenado YA registra el historial automáticamente.
    /// NO se debe insertar historial desde aquí para evitar duplicados (ORA-00001).
    /// </summary>
    public ResultadoOperacion ActualizarDescuentoGeneral(decimal nuevoPorcentaje, int usuarioId, string motivo, string? ip = null)
    {
        try
        {
            // Validaciones
            if (nuevoPorcentaje <= 0 || nuevoPorcentaje > 1)
                return ResultadoOperacion.Fallo("El porcentaje debe estar entre 0.01 y 1.00 (1% a 100%).");

            if (usuarioId <= 0)
                return ResultadoOperacion.Fallo("ID de usuario no válido.");

            if (string.IsNullOrWhiteSpace(motivo))
                return ResultadoOperacion.Fallo("El motivo del cambio es obligatorio para la auditoría.");

            // Obtener valor anterior solo para mostrar en mensaje de éxito
            var parametro = _parametroDAO.ObtenerPorClave(ClavePorcentajeDescuento);
            string valorAnterior = parametro?.Valor ?? DefaultPorcentajeDescuento.ToString("G", System.Globalization.CultureInfo.InvariantCulture);
            string valorNuevo = nuevoPorcentaje.ToString("G", System.Globalization.CultureInfo.InvariantCulture);

            // Si no existe el parámetro, crearlo
            if (parametro is null)
            {
                _parametroDAO.Insertar(new ParametroSistema
                {
                    Clave = ClavePorcentajeDescuento,
                    Valor = valorNuevo,
                    Descripcion = "Descuento aplicado a productos en ventana crítica (días antes del vencimiento)"
                });
            }
            else
            {
                // ✅ SOLO llamar al procedimiento de Oracle
                // ELIMINADO: _historialParametroDAO.Insertar() porque el procedimiento ya lo hace
                // Esto evita el error ORA-00001 (restricción única violada)
                _parametroDAO.ActualizarDescuentoGeneral(valorNuevo, usuarioId, motivo.Trim(), ip ?? "127.0.0.1");
            }

            // Intentar parsear el valor anterior para mostrar porcentaje
            decimal valorAnteriorDecimal;
            if (!decimal.TryParse(valorAnterior, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out valorAnteriorDecimal))
            {
                valorAnteriorDecimal = DefaultPorcentajeDescuento;
            }

            return ResultadoOperacion.Exito($"Descuento general actualizado de {valorAnteriorDecimal:P0} a {nuevoPorcentaje:P0}.");
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo($"Error al actualizar descuento general: {ex.Message}");
        }
    }

    /// <summary>
    /// Actualiza el descuento individual de un producto.
    /// Este método SÍ inserta historial porque el procedimiento de Oracle
    /// para descuentos de producto NO lo hace automáticamente.
    /// </summary>
    public ResultadoOperacion ActualizarDescuentoProducto(int productoId, decimal? nuevoPorcentaje, int usuarioId, string motivo, string? ip = null)
    {
        try
        {
            // Validaciones
            if (productoId <= 0)
                return ResultadoOperacion.Fallo("ID de producto no válido.");

            if (usuarioId <= 0)
                return ResultadoOperacion.Fallo("ID de usuario no válido.");

            if (string.IsNullOrWhiteSpace(motivo))
                return ResultadoOperacion.Fallo("El motivo del cambio es obligatorio para la auditoría.");

            if (nuevoPorcentaje.HasValue && (nuevoPorcentaje.Value <= 0 || nuevoPorcentaje.Value > 1))
                return ResultadoOperacion.Fallo("El porcentaje debe estar entre 0.01 y 1.00 (1% a 100%), o nulo para usar descuento general.");

            // Obtener el producto para validar que existe y obtener datos para el historial
            var producto = _productoDAO.ObtenerPorId(productoId);
            if (producto == null)
                return ResultadoOperacion.Fallo("Producto no encontrado.");

            decimal? descuentoAnterior = producto.DescuentoProximidadVencimiento;

            // Llamar al procedimiento de Oracle para actualizar el descuento del producto
            _parametroDAO.ActualizarDescuentoProducto(productoId, nuevoPorcentaje, usuarioId, motivo, ip ?? "127.0.0.1");

            string mensaje = nuevoPorcentaje.HasValue
                ? $"Descuento del producto '{producto.Nombre}' actualizado de {(descuentoAnterior.HasValue ? descuentoAnterior.Value.ToString("P0") : "General (sin descuento personalizado)")} a {nuevoPorcentaje.Value:P0}."
                : $"Descuento personalizado eliminado para el producto '{producto.Nombre}'. Ahora utiliza el descuento general del sistema.";

            return ResultadoOperacion.Exito(mensaje);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo($"Error al actualizar descuento del producto: {ex.Message}");
        }
    }
    public ResultadoOperacion ActualizarDiasVentanaCritica(int nuevosDias, int usuarioId, string motivo, string? ip = null)
    {
        try
        {
            if (nuevosDias <= 0 || nuevosDias > 365)
                return ResultadoOperacion.Fallo("Los días deben estar entre 1 y 365.");

            string valorNuevo = nuevosDias.ToString();

            _parametroDAO.ActualizarParametroGeneral("DIAS_VENTANA_CRITICA", valorNuevo, usuarioId, motivo, ip ?? "127.0.0.1");

            return ResultadoOperacion.Exito($"Días de ventana crítica actualizados a {nuevosDias} días.");
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo($"Error al actualizar días: {ex.Message}");
        }
    }
}