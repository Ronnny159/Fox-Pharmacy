using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity;
using System.Security.Cryptography;
using System.Text;

namespace BLL.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioDAO _usuarioDAO;

    public UsuarioService(IUsuarioDAO usuarioDAO)
    {
        _usuarioDAO = usuarioDAO;
    }

    public ResultadoOperacion Autenticar(string nombreUsuario, string contrasena)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                return ResultadoOperacion.Fallo("El nombre de usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(contrasena))
                return ResultadoOperacion.Fallo("La contraseña es obligatoria.");

            var usuario = _usuarioDAO.ObtenerPorCredenciales(nombreUsuario.ToLower(), contrasena);

            if (usuario is null)
                return ResultadoOperacion.Fallo("Credenciales incorrectas.");
            if (usuario.Estado != 'A')
                return ResultadoOperacion.Fallo("La cuenta está desactivada.");

            var sesion = new
            {
                usuario.IdUsuario,
                usuario.NombreUsuario,
                usuario.NombreCompleto,
                usuario.DocumentoIdentidad,
                Rol = usuario.Rol,
                usuario.EsAdministrador,
                usuario.PuedeModificarConfiguracion
            };

            return ResultadoOperacion.Exito($"Bienvenido, {usuario.NombreCompleto}.", sesion);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo(ex);
        }
    }

    public ResultadoOperacion ObtenerPorId(int id)
    {
        try
        {
            if (id <= 0) return ResultadoOperacion.Fallo("ID no válido.");
            var usuario = _usuarioDAO.ObtenerPorId(id);
            if (usuario is null) return ResultadoOperacion.Fallo($"Usuario con ID {id} no encontrado.");
            return ResultadoOperacion.Exito($"Usuario '{usuario.NombreCompleto}' encontrado.", usuario);
        }
        catch (Exception ex) { return ResultadoOperacion.Fallo(ex); }
    }

    public ResultadoOperacion ObtenerTodos()
    {
        try
        {
            var usuarios = _usuarioDAO.ObtenerTodos();
            if (!usuarios.Any()) return ResultadoOperacion.Exito("No hay usuarios.", new List<object>());
            return ResultadoOperacion.Exito($"{usuarios.Count()} usuario(s) encontrados.", usuarios);
        }
        catch (Exception ex) { return ResultadoOperacion.Fallo(ex); }
    }

    public ResultadoOperacion Registrar(RegistroUsuarioDTO dto)
    {
        try
        {
            // Validaciones de negocio
            if (string.IsNullOrWhiteSpace(dto.PrimerNombre))
                return ResultadoOperacion.Fallo("El primer nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.PrimerApellido))
                return ResultadoOperacion.Fallo("El primer apellido es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.NombreUsuario))
                return ResultadoOperacion.Fallo("El nombre de usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.Contrasena))
                return ResultadoOperacion.Fallo("La contraseña es obligatoria.");
            if (dto.Contrasena.Length < 6)
                return ResultadoOperacion.Fallo("La contraseña debe tener al menos 6 caracteres.");
            if (string.IsNullOrWhiteSpace(dto.DocumentoIdentidad))
                return ResultadoOperacion.Fallo("El documento de identidad es obligatorio.");
            if (dto.Rol != '1' && dto.Rol != '2' && dto.Rol != '3' && dto.Rol != '4')
                return ResultadoOperacion.Fallo("El rol seleccionado no es válido.");

            // Documento ya registrado
            var existente = _usuarioDAO.ObtenerPorDocumento(dto.DocumentoIdentidad);
            if (existente is not null)
                return ResultadoOperacion.Fallo($"Ya existe un usuario con el documento '{dto.DocumentoIdentidad}'.");

            // Construir nombre completo omitiendo partes vacías
            string nombreCompleto = string.Join(" ",
                new[] { dto.PrimerNombre.Trim(), dto.SegundoNombre?.Trim(),
                        dto.PrimerApellido.Trim(), dto.SegundoApellido?.Trim() }
                .Where(p => !string.IsNullOrWhiteSpace(p)));

            var nuevoUsuario = new Usuario
            {
                NombreUsuario = dto.NombreUsuario.ToLower().Trim(),
                HashContrasena = CalcularHashSHA256(dto.Contrasena),
                NombreCompleto = nombreCompleto,
                Rol = dto.Rol,
                DocumentoIdentidad = dto.DocumentoIdentidad.Trim(),
                Estado = 'A'
            };

            _usuarioDAO.Insertar(nuevoUsuario);

            return ResultadoOperacion.Exito($"Usuario '{nombreCompleto}' registrado exitosamente.");
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Fallo(ex);
        }
    }

    private static string CalcularHashSHA256(string contrasena)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(contrasena));
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (byte b in bytes) sb.Append(b.ToString("x2"));
        return sb.ToString();
    }


    public ResultadoOperacion Actualizar(EditarUsuarioDTO dto)
    {
        try
        {
            if (dto.IdUsuario <= 0)
                return ResultadoOperacion.Fallo("ID de usuario no válido.");
            if (string.IsNullOrWhiteSpace(dto.NombreCompleto))
                return ResultadoOperacion.Fallo("El nombre completo es obligatorio.");
            if (dto.Rol != '1' && dto.Rol != '2' && dto.Rol != '3' && dto.Rol != '4')
                return ResultadoOperacion.Fallo("Rol inválido.");
            if (dto.Estado != 'A' && dto.Estado != 'I')
                return ResultadoOperacion.Fallo("Estado inválido.");
            if (dto.IdAdministrador <= 0)
                return ResultadoOperacion.Fallo("Se requiere un administrador para esta acción.");

            var usuario = new Usuario
            {
                IdUsuario = dto.IdUsuario,
                NombreCompleto = dto.NombreCompleto.Trim(),
                Rol = dto.Rol,
                Estado = dto.Estado
            };

            _usuarioDAO.Actualizar(usuario, dto.IdAdministrador);
            return ResultadoOperacion.Exito("Usuario actualizado exitosamente.");
        }
        catch (Exception ex) { return ResultadoOperacion.Fallo(ex); }
    }


    public ResultadoOperacion CambiarEstado(int idUsuario, char nuevoEstado, int idAdministrador)
    {
        try
        {
            if (idUsuario <= 0)
                return ResultadoOperacion.Fallo("ID de usuario no válido.");
            if (nuevoEstado != 'A' && nuevoEstado != 'I')
                return ResultadoOperacion.Fallo("Estado inválido.");
            if (idAdministrador <= 0)
                return ResultadoOperacion.Fallo("Se requiere un administrador para esta acción.");
            if (idUsuario == idAdministrador && nuevoEstado == 'I')
                return ResultadoOperacion.Fallo("No puede desactivar su propio usuario.");

            _usuarioDAO.CambiarEstado(idUsuario, nuevoEstado, idAdministrador);
            return ResultadoOperacion.Exito(
                $"Usuario {(nuevoEstado == 'A' ? "activado" : "desactivado")} exitosamente.");
        }
        catch (Exception ex) { return ResultadoOperacion.Fallo(ex); }
    }

    public ResultadoOperacion ResetearContrasena(int idUsuario, string passwordNueva, int idAdministrador)
    {
        try
        {
            if (idUsuario <= 0)
                return ResultadoOperacion.Fallo("ID de usuario no válido.");
            if (string.IsNullOrWhiteSpace(passwordNueva) || passwordNueva.Length < 4)
                return ResultadoOperacion.Fallo("La contraseña debe tener al menos 4 caracteres.");
            if (idAdministrador <= 0)
                return ResultadoOperacion.Fallo("Se requiere un administrador para esta acción.");

            _usuarioDAO.ResetearContrasena(idUsuario, passwordNueva, idAdministrador);
            return ResultadoOperacion.Exito("Contraseña reseteada exitosamente.");
        }
        catch (Exception ex) { return ResultadoOperacion.Fallo(ex); }
    }
}