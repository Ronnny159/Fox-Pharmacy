using Oracle.ManagedDataAccess.Client;
using DAL.Core;
using DAL.Interfaces;
using Entity;
using System.Data;

namespace DAL.DAO;

public class UsuarioDAO : BaseDAO, IUsuarioDAO
{
    public UsuarioDAO(IOracleConnectionFactory conexionFactory) : base(conexionFactory) { }

    public Usuario? ObtenerPorCredenciales(string nombreUsuario, string contrasena)
    {
        Usuario? resultado = null;
        EjecutarCursor("PKG_PHARMASMART_CONFIG.OBTENER_USUARIO_POR_CREDENCIALES",
            cmd =>
            {
                cmd.Parameters.Add("p_nombre", OracleDbType.Varchar2).Value = nombreUsuario;
                cmd.Parameters.Add("p_hash", OracleDbType.Varchar2).Value = contrasena;
            },
            reader => { if (reader.Read()) resultado = MapearUsuario(reader); });
        return resultado;
    }

    public Usuario? ObtenerPorId(int id)
    {
        Usuario? resultado = null;
        EjecutarCursor("PKG_PHARMASMART_CONFIG.OBTENER_USUARIO_POR_ID",
            cmd => cmd.Parameters.Add("p_id_usuario", OracleDbType.Int32).Value = id,
            reader => { if (reader.Read()) resultado = MapearUsuario(reader); });
        return resultado;
    }

    public Usuario? ObtenerPorDocumento(string documento)
    {
        Usuario? resultado = null;
        EjecutarCursor("PKG_PHARMASMART_CONFIG.OBTENER_USUARIO_POR_DOCUMENTO",
            cmd => cmd.Parameters.Add("p_doc", OracleDbType.Varchar2).Value = documento,
            reader => { if (reader.Read()) resultado = MapearUsuario(reader); });
        return resultado;
    }

    public List<Usuario> ObtenerTodos()
    {
        var lista = new List<Usuario>();
        EjecutarCursor("PKG_PHARMASMART_CONFIG.OBTENER_TODOS_USUARIOS",
            cmd => { },
            reader => { while (reader.Read()) lista.Add(MapearUsuario(reader)); });
        return lista;
    }

    public void Insertar(Usuario usuario)
    {
        EjecutarProcedimientoConOut(
            "PKG_PHARMASMART_CONFIG.REGISTRAR_USUARIO_PROC",
            cmd =>
            {
                cmd.Parameters.Add("p_nombre_usuario", OracleDbType.Varchar2).Value = usuario.NombreUsuario;
                cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = usuario.HashContrasena;
                cmd.Parameters.Add("p_nombre_completo", OracleDbType.Varchar2).Value = usuario.NombreCompleto;
                cmd.Parameters.Add("p_rol", OracleDbType.Char).Value = usuario.Rol;
                cmd.Parameters.Add("p_documento_identidad", OracleDbType.Varchar2).Value = usuario.DocumentoIdentidad;

                // Parámetros OUT
                cmd.Parameters.Add(new OracleParameter("p_success", OracleDbType.Boolean)
                { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new OracleParameter("p_mensaje", OracleDbType.Varchar2, 500)
                { Direction = ParameterDirection.Output });
            },
            cmd =>
            {
                // Leer los OUT después de ejecutar
                bool exito = cmd.Parameters["p_success"].Value?.ToString()?.ToUpper() == "TRUE";
                string mensaje = cmd.Parameters["p_mensaje"].Value?.ToString() ?? string.Empty;

                if (!exito)
                    throw new Exception(mensaje);
            });
    }

    public void Actualizar(Usuario usuario, int idAdministrador)
    {
        EjecutarProcedimiento("PKG_PHARMASMART_CONFIG.ACTUALIZAR_USUARIO", cmd =>
        {
            cmd.Parameters.Add("p_id_usuario", OracleDbType.Int32).Value = usuario.IdUsuario;
            cmd.Parameters.Add("p_nombre_completo", OracleDbType.Varchar2).Value = usuario.NombreCompleto;
            cmd.Parameters.Add("p_rol", OracleDbType.Char).Value = usuario.Rol;
            cmd.Parameters.Add("p_estado", OracleDbType.Char).Value = usuario.Estado;
            cmd.Parameters.Add("p_id_administrador", OracleDbType.Int32).Value = idAdministrador;
        });
    }

    private Usuario MapearUsuario(OracleDataReader reader)
    {
        // Algunos cursores no retornan HASH_CONTRASENA (ej: OBTENER_TODOS_USUARIOS),
        // por eso se verifica si la columna existe antes de leerla.
        bool tieneHash = TieneColumna(reader, "HASH_CONTRASENA");

        return new Usuario
        {
            IdUsuario = reader.GetInt32(reader.GetOrdinal("ID_USUARIO")),
            NombreUsuario = LeerString(reader, "NOMBRE_USUARIO"),
            HashContrasena = tieneHash ? LeerString(reader, "HASH_CONTRASENA") : string.Empty,
            NombreCompleto = LeerString(reader, "NOMBRE_COMPLETO"),
            Rol = LeerChar(reader, "ROL"),
            DocumentoIdentidad = LeerString(reader, "DOCUMENTO_IDENTIDAD"),
            Estado = LeerChar(reader, "ESTADO"),
            FechaCreacion = LeerFechaNulo(reader, "FECHA_CREACION") ?? DateTime.MinValue
        };
    }

    /// <summary>
    /// Verifica si una columna existe en el resultado actual del reader.
    /// Necesario porque distintos cursores de Oracle retornan columnas distintas.
    /// </summary>
    private static bool TieneColumna(OracleDataReader reader, string columna)
    {
        for (int i = 0; i < reader.FieldCount; i++)
            if (reader.GetName(i).Equals(columna, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    IEnumerable<Usuario> IUsuarioDAO.ObtenerTodos()
    {
        return ObtenerTodos();
    }
    public void CambiarEstado(int idUsuario, char nuevoEstado, int idAdministrador)
    {
        EjecutarProcedimiento("PKG_PHARMASMART_CONFIG.CAMBIAR_ESTADO_USUARIO", cmd =>
        {
            cmd.Parameters.Add("p_id_usuario", OracleDbType.Int32).Value = idUsuario;
            cmd.Parameters.Add("p_nuevo_estado", OracleDbType.Char).Value = nuevoEstado;
            cmd.Parameters.Add("p_id_administrador", OracleDbType.Int32).Value = idAdministrador;
        });
    }

    public void ResetearContrasena(int idUsuario, string passwordNueva, int idAdministrador)
    {
        EjecutarProcedimiento("PKG_PHARMASMART_CONFIG.RESETEAR_CONTRASENA", cmd =>
        {
            cmd.Parameters.Add("p_id_usuario", OracleDbType.Int32).Value = idUsuario;
            cmd.Parameters.Add("p_password_nueva", OracleDbType.Varchar2).Value = passwordNueva;
            cmd.Parameters.Add("p_id_administrador", OracleDbType.Int32).Value = idAdministrador;
        });
    }
}