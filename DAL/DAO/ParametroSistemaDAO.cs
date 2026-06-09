using Oracle.ManagedDataAccess.Client;
using DAL.Core;
using DAL.Interfaces;
using Entity;
using System.Data;

namespace DAL.DAO;

public class ParametroSistemaDAO : BaseDAO, IParametroSistemaDAO
{
    public ParametroSistemaDAO(IOracleConnectionFactory conexionFactory) : base(conexionFactory) { }

    /// <summary>
    /// Obtiene un parámetro por su clave usando la función OBTENER_PARAMETRO del package.
    /// CORREGIDO: Ahora llama correctamente a la función, no a un procedimiento con cursor.
    /// </summary>
    public ParametroSistema? ObtenerPorClave(string clave)
    {
        ParametroSistema? resultado = null;
        EjecutarCursor("PKG_PHARMASMART_CONFIG.OBTENER_PARAMETRO",
            cmd =>
            {
                cmd.Parameters.Add("p_clave", OracleDbType.Varchar2).Value = clave;
            },
            reader =>
            {
                if (reader.Read())
                {
                    resultado = new ParametroSistema
                    {
                        IdParametro = reader.GetInt32(reader.GetOrdinal("ID_PARAMETRO")),
                        Clave = reader.GetString(reader.GetOrdinal("CLAVE")),
                        Valor = reader.GetString(reader.GetOrdinal("VALOR")),
                        Descripcion = reader.IsDBNull(reader.GetOrdinal("DESCRIPCION")) ? null : reader.GetString(reader.GetOrdinal("DESCRIPCION"))
                    };
                }
            });
        return resultado;
    }

    /// <summary>
    /// Obtiene la descripción de un parámetro desde la tabla PARAMETROS_SISTEMA
    /// </summary>
    private string ObtenerDescripcionParametro(string clave)
    {
        try
        {
            using var conexion = ObtenerConexion();
            using var comando = new OracleCommand("SELECT DESCRIPCION FROM PARAMETROS_SISTEMA WHERE CLAVE = :clave", conexion);
            comando.Parameters.Add("clave", OracleDbType.Varchar2).Value = clave;

            var resultado = comando.ExecuteScalar();
            return resultado?.ToString() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Obtiene todos los parámetros del sistema
    /// </summary>
    public List<ParametroSistema> ObtenerTodos()
    {
        var lista = new List<ParametroSistema>();
        EjecutarCursor("PKG_PHARMASMART_CONFIG.OBTENER_TODOS_PARAMETROS",
            cmd => { },
            reader => { while (reader.Read()) lista.Add(MapearParametro(reader)); });
        return lista;
    }

    /// <summary>
    /// Inserta un nuevo parámetro en el sistema
    /// </summary>
    public void Insertar(ParametroSistema parametro)
    {
        EjecutarProcedimiento("PKG_PHARMASMART_CONFIG.INSERTAR_PARAMETRO", cmd =>
        {
            cmd.Parameters.Add("p_clave", OracleDbType.Varchar2).Value = parametro.Clave;
            cmd.Parameters.Add("p_valor", OracleDbType.Varchar2).Value = parametro.Valor;
            cmd.Parameters.Add("p_desc", OracleDbType.Varchar2).Value = parametro.Descripcion ?? (object)DBNull.Value;
        });
    }

    /// <summary>
    /// Actualiza el descuento general llamando al procedimiento almacenado.
    /// El procedimiento se encarga de validar permisos y registrar el historial.
    /// ⚠️ IMPORTANTE: NO insertar historial adicional desde C# para evitar ORA-00001.
    /// </summary>
    public void ActualizarDescuentoGeneral(string nuevoValor, int usuarioId, string motivo, string ip)
    {
        EjecutarProcedimiento("PKG_PHARMASMART_CONFIG.ACTUALIZAR_DESCUENTO_GENERAL",
            cmd =>
            {
                cmd.Parameters.Add("p_nuevo_valor", OracleDbType.Varchar2).Value = nuevoValor;
                cmd.Parameters.Add("p_id_usuario", OracleDbType.Int32).Value = usuarioId;
                cmd.Parameters.Add("p_motivo", OracleDbType.Varchar2).Value = motivo;
                cmd.Parameters.Add("p_ip", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(ip) ? (object)DBNull.Value : ip;
            });
    }

    /// <summary>
    /// Actualiza el descuento individual de un producto
    /// </summary>
    public void ActualizarDescuentoProducto(int productoId, decimal? descuento, int usuarioId, string motivo, string ip)
    {
        try
        {
            using var conexion = ObtenerConexion();
            using var comando = new OracleCommand("PKG_PHARMASMART_CONFIG.ACTUALIZAR_DESCUENTO_PRODUCTO", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("p_id_producto", OracleDbType.Int32).Value = productoId;
            comando.Parameters.Add("p_descuento", OracleDbType.Decimal).Value = descuento.HasValue ? descuento.Value : (object)DBNull.Value;
            comando.Parameters.Add("p_id_usuario", OracleDbType.Int32).Value = usuarioId;
            comando.Parameters.Add("p_motivo", OracleDbType.Varchar2).Value = motivo;
            comando.Parameters.Add("p_ip", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(ip) ? (object)DBNull.Value : ip;

            comando.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al actualizar descuento del producto: {ex.Message}", ex);
        }
    }

    public void ActualizarParametroGeneral(string clave, string nuevoValor, int usuarioId, string motivo, string ip)
    {
        using var conexion = ObtenerConexion();

        // 1. Obtener valor anterior
        string valorAnterior = "";
        string querySelect = "SELECT VALOR FROM PARAMETROS_SISTEMA WHERE CLAVE = :clave";
        using var cmdSelect = new OracleCommand(querySelect, conexion);
        cmdSelect.Parameters.Add("clave", OracleDbType.Varchar2).Value = clave;
        var resultado = cmdSelect.ExecuteScalar();
        valorAnterior = resultado?.ToString() ?? "";

        // 2. Actualizar valor
        string queryUpdate = "UPDATE PARAMETROS_SISTEMA SET VALOR = :nuevo_valor WHERE CLAVE = :clave";
        using var cmdUpdate = new OracleCommand(queryUpdate, conexion);
        cmdUpdate.Parameters.Add("nuevo_valor", OracleDbType.Varchar2).Value = nuevoValor;
        cmdUpdate.Parameters.Add("clave", OracleDbType.Varchar2).Value = clave;
        cmdUpdate.ExecuteNonQuery();

        // 3. Insertar en historial
        string queryHistorial = @"INSERT INTO HISTORIAL_PARAMETROS 
        (CLAVE_PARAMETRO, VALOR_ANTERIOR, VALOR_NUEVO, MOTIVO, ID_USUARIO, DIRECCION_IP) 
        VALUES (:clave, :valor_anterior, :nuevo_valor, :motivo, :id_usuario, :ip)";

        using var cmdHistorial = new OracleCommand(queryHistorial, conexion);
        cmdHistorial.Parameters.Add("clave", OracleDbType.Varchar2).Value = clave;
        cmdHistorial.Parameters.Add("valor_anterior", OracleDbType.Varchar2).Value = valorAnterior;
        cmdHistorial.Parameters.Add("nuevo_valor", OracleDbType.Varchar2).Value = nuevoValor;
        cmdHistorial.Parameters.Add("motivo", OracleDbType.Varchar2).Value = motivo;
        cmdHistorial.Parameters.Add("id_usuario", OracleDbType.Int32).Value = usuarioId;
        cmdHistorial.Parameters.Add("ip", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(ip) ? (object)DBNull.Value : ip;
        cmdHistorial.ExecuteNonQuery();
    }

    /// <summary>
    /// Mapea una fila del cursor a un objeto ParametroSistema
    /// </summary>
    private ParametroSistema MapearParametro(OracleDataReader reader)
    {
        return new ParametroSistema
        {
            IdParametro = reader.GetInt32(reader.GetOrdinal("ID_PARAMETRO")),
            Clave = LeerString(reader, "CLAVE"),
            Valor = LeerString(reader, "VALOR"),
            Descripcion = LeerString(reader, "DESCRIPCION")
        };
    }

    /// <summary>
    /// Implementación explícita de la interfaz para ObtenerTodos
    /// </summary>
    IEnumerable<ParametroSistema> IParametroSistemaDAO.ObtenerTodos()
    {
        return ObtenerTodos();
    }
}