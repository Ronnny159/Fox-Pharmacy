using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class EditarUsuarioDTO
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public char Rol { get; set; }
        public char Estado { get; set; }
        public int IdAdministrador { get; set; }
    }
}
