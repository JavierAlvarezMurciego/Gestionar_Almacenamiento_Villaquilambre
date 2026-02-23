using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestionar_Almacen_Mejorado.Comunes
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Contraseña { get; set; } = string.Empty;
        public bool Sw_Administrador { get; set; }
    }
}
