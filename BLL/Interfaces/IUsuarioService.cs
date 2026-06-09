using System;
using BLL.DTOs;
using Entity;

namespace BLL.Interfaces;

/// <summary>
/// Contrato para la lógica de negocio relacionada con usuarios y autenticación.
/// </summary>
public interface IUsuarioService
{
    ResultadoOperacion Autenticar(string nombreUsuario, string contrasena);
    ResultadoOperacion ObtenerPorId(int id);
    ResultadoOperacion ObtenerTodos();

    /// <summary>
    /// Registra un nuevo usuario aplicando validaciones de negocio.
    /// </summary>
    ResultadoOperacion Registrar(RegistroUsuarioDTO dto);

    ResultadoOperacion Actualizar(EditarUsuarioDTO dto);

    ResultadoOperacion CambiarEstado(int idUsuario, char nuevoEstado, int idAdministrador);

    ResultadoOperacion ResetearContrasena(int idUsuario, string passwordNueva, int idAdministrador);

}