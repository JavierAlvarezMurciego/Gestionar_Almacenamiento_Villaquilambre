using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Formularios;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Gestionar_Almacen_Mejorado.Interfaces
{
    public interface InterfazUsuario
    {
        Task<UsuarioDTO> ObtenerUsuario(string nombreCompleto, string contrasenya);
        Task<UsuarioDTO> ActualizarContrasenya(int id, string contrasenya);
        Task<IEnumerable<UsuarioDTO>> ObtenerUsuarios(string filtro);
        Task<UsuarioDTO> ObtenerUsuarioAdmin(int id);
        Task<ModelosPrueba.Usuario> CrearUsuario(string nombre, string apellido, string contrasenya, bool admin);
    }

    public class RepositorioUsuario : InterfazUsuario {
        private readonly AlmacenamientoContexto contexto; 

        public RepositorioUsuario (AlmacenamientoContexto contexto){
            this.contexto = contexto;
        }

        public async Task<UsuarioDTO> ObtenerUsuario(string nombreCompleto, string contrasenya)
        {
            // Como el usuario me sea null me saltará excepción
            var usuario = await contexto.Usuarios
                   .FirstOrDefaultAsync(u => (u.Nombre + " " + u.Apellido) == nombreCompleto); // (Opcional) Me falta lo de aceptar acentos (si lo pongo se me rompe)

            if (usuario == null) return null;

            ContrasenyaSegura contra = new ContrasenyaSegura();
            string hashBD = contra.CrearHashSHA256(contrasenya);

            if (contrasenya != usuario.Contraseña) // Comparar las contraseñas hasheadas
            {
                return null; // contraseña incorrecta
            }

            MiValorId.ValorCompartidoIdUsuario = usuario.Id; // Le asigno el id a mi variable estática

            return new UsuarioDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre ?? "",
                Apellido = usuario.Apellido ?? "",
                Contraseña = hashBD ?? ""
            };
        }
        public async Task<UsuarioDTO> ObtenerUsuarioAdmin(int id)
        {
            var usuario = await contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return null;

            return new UsuarioDTO
            {
                Id = usuario.Id,
                Sw_Administrador = (bool)usuario.SwAdministrador
            };
        }
        public async Task<IEnumerable<UsuarioDTO>> ObtenerUsuarios(string filtro)
        {
            var usuarios = contexto.Usuarios
                          .Select(usuario => new UsuarioDTO
                          {
                              Id = usuario.Id,
                              Nombre = usuario.Nombre ?? "",
                              Apellido = usuario.Apellido ?? "",
                              Contraseña = usuario.Contraseña ?? "",
                              Sw_Administrador = (bool)usuario.SwAdministrador
                          });
            if (!string.IsNullOrEmpty(filtro))
            {
                // Collate y el string puesto para que al usuario si no pone cualquier tipo de acento me lo busque por igual
                usuarios = usuarios.Where(x => EF.Functions.Like(EF.Functions.Collate(x.Nombre, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                || EF.Functions.Like(EF.Functions.Collate(x.Apellido, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%"));
            }

            return await usuarios.ToListAsync();
        }

        public async Task<ModelosPrueba.Usuario> CrearUsuario(string nombre, string apellido, string contrasenya, bool admin)
        {
            // Comprueba que el nombre y el apellido
            bool existe = await contexto.Usuarios
             .AnyAsync(u => EF.Functions.Collate(u.Nombre, "SQL_Latin1_General_CP1_CI_AI") == nombre &&
                            EF.Functions.Collate(u.Apellido, "SQL_Latin1_General_CP1_CI_AI") == apellido);

            // Mensaje para controlar que no se cree el usuario 
            if (existe)
            {
                MessageBox.Show("Este usuario ya existe en la base de datos con el mismo nombre y mismo apellido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null; // Devolver nada 
            }

            // Lo hice para que solo el primer usuario fuese el admin y los demás no (se podría eliminar)
            bool noHayNingunUsuario = !await contexto.Usuarios.AnyAsync(); 

            if (noHayNingunUsuario)
            {
                nombre = "Admin"; // Nombre por defecto
                apellido = "Sistema"; // Apellido por defecto
                ContrasenyaSegura contra = new ContrasenyaSegura();
                string hashDefecto = contra.CrearHashSHA256("12345"); // Contraseña por defecto
                contrasenya = hashDefecto;
            }

            var usuario = new ModelosPrueba.Usuario
            {
                Nombre = nombre,
                Apellido = apellido,
                Contraseña = contrasenya,
                SwAdministrador = noHayNingunUsuario || admin // Como al final podía a ver la opción de más admin pues lo controlo
            };

            await contexto.Usuarios.AddAsync(usuario);
            await contexto.SaveChangesAsync();

            return new ModelosPrueba.Usuario
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre ?? "",
                Apellido = usuario.Apellido ?? "",
                Contraseña = usuario.Contraseña ?? "",
                SwAdministrador = usuario.SwAdministrador              
            };          
        }
        public async Task<UsuarioDTO> ActualizarContrasenya(int id, string contrasenya)
        {
            var usuario = await contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return null;

            usuario.Contraseña = contrasenya;
            await contexto.SaveChangesAsync();

            return new UsuarioDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre ?? "",
                Apellido = usuario.Apellido ?? "",
                Contraseña = usuario.Contraseña ?? "",
            };

        }
    }
}
