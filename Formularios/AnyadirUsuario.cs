using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;


namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class AnyadirUsuario : Form
    {
        public AnyadirUsuario()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
        }

        private async Task crearUsuario(string nom = "", string ap = "", string contra = "", bool admin = false)
        {
            var factory = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = factory.CreateDbContext(Array.Empty<string>());

            InterfazUsuario interfaz = new RepositorioUsuario(contexto);

            await interfaz.CrearUsuario(txtfNombre.Text, txtfApellido.Text, contra, MiValorId.ValorCompartidoAdmin);
        }

        private async void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfNombre.Text) || string.IsNullOrEmpty(txtfApellido.Text) || cbAdmin.SelectedIndex == -1)
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                ContrasenyaSegura contrasenya = new ContrasenyaSegura();
                string hashContra = contrasenya.CrearHashSHA256("12345");
                await crearUsuario(txtfNombre.Text, txtfApellido.Text, hashContra, MiValorId.ValorCompartidoAdmin); // Contraseña por defecto
                Debug.WriteLine("Es admin? : " + MiValorId.ValorCompartidoAdmin);
                Close();
            }
        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbAdmin.SelectedIndex == 0) 
            { 
                MiValorId.ValorCompartidoAdmin = true; // Es adminstrador
            } else if (cbAdmin.SelectedIndex == 1)
            {
                MiValorId.ValorCompartidoAdmin = false; // No es adminstrador
            }
        }
    }
}
