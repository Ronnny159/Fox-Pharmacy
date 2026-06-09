using Entity;

namespace DAL.Interfaces;

/// <summary>
/// Contrato para operaciones de acceso a datos de la entidad ParametroSistema.
/// </summary>
public interface IParametroSistemaDAO
{
    ParametroSistema? ObtenerPorClave(string clave);
    IEnumerable<ParametroSistema> ObtenerTodos();
    void Insertar(ParametroSistema parametro);

    /// <summary>
    /// Actualiza el descuento general llamando al procedimiento almacenado.
    /// El procedimiento se encarga de validar permisos y registrar el historial.
    /// </summary>
    void ActualizarDescuentoGeneral(string nuevoValor, int usuarioId, string motivo, string ip);

    /// <summary>
    /// Actualiza el descuento individual de un producto.
    /// </summary>
    void ActualizarDescuentoProducto(int productoId, decimal? descuento, int usuarioId, string motivo, string ip);

    void ActualizarParametroGeneral(string clave, string nuevoValor, int usuarioId, string motivo, string ip);
}