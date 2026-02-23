using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class CambiarContrasenya : Form
    {
        private InterfazUsuario repositorio;
        public CambiarContrasenya()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
 
            var opciones = new DbContextOptionsBuilder<AlmacenamientoContexto>()
              .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog = inventario_obra;Integrated Security=True;")
              .Options;

            var contexto = new AlmacenamientoContexto(opciones);
            repositorio = new RepositorioUsuario(contexto);
        }

        public async Task nuevaContrasenya(int id, string contrasenya = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazUsuario interfaz = new RepositorioUsuario(contexto);
            await interfaz.ActualizarContrasenya(MiValorId.ValorCompartidoIdUsuario, contrasenya);
        }

        private void CambiarContrasenya_Load(object sender, EventArgs e)
        {
            txtfUsuario.Text = MiValorId.ValorCompartidoNombreCompleto;
            //txtfContra.Focus();
        }

        private async void bAceptar_ClickAsync(object sender, EventArgs e)
        {
            PantallaPrincipal pantallaPrincipal = new PantallaPrincipal();
            string nomAp = txtfUsuario.Text;
            string contrasenya = txtfContra.Text;
            ContrasenyaSegura contra = new ContrasenyaSegura();
            string hashIngresado = contra.CrearHashSHA256(contrasenya);
            UsuarioDTO usuario = await repositorio.ObtenerUsuario(nomAp, hashIngresado);
            Debug.WriteLine("El id del usuario es: " + MiValorId.ValorCompartidoIdUsuario);


            if (string.IsNullOrEmpty(txtfUsuario.Text) || string.IsNullOrEmpty(txtfContra.Text) || string.IsNullOrEmpty(txtfRepContra.Text))
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (txtfRepContra.Text != txtfContra.Text)
                {
                    txtfContra.Text = "";
                    txtfRepContra.Text = "";
                    MessageBox.Show("Las contraseñas no coinciden\nVuelva a introducir de nuevo las contraseñas", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                await nuevaContrasenya(MiValorId.ValorCompartidoIdUsuario,hashIngresado);
                pantallaPrincipal.ShowDialog();
                Close();
            }
        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
