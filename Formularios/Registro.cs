using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using System.Diagnostics;


namespace Gestionar_Almacen_Mejorado.Formularios
{
    /*
     * Esta clase NO LA ESTOY UTILIZANDO para nada, ELIMINARLA
     */
    public partial class Registro : Form
    {
        public Registro()
        {
            this.StartPosition = FormStartPosition.CenterParent;
            InitializeComponent();
        }

        public async Task crearCargaUsuario(string nombre, string apellido, string contrasenya)
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazUsuario interfaz = new RepositorioUsuario(contexto);
            await interfaz.CrearUsuario(nombre, apellido, contrasenya, MiValorId.ValorCompartidoAdmin);
            Debug.WriteLine("Es un administrador?: " + MiValorId.ValorCompartidoAdmin);
        }

        private async void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfNom.Text) || string.IsNullOrEmpty(txtfApellido.Text) || string.IsNullOrEmpty(txtfContra.Text) || string.IsNullOrEmpty(txtfRepContra.Text))
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string nombre = txtfNom.Text;
                string apellido = txtfApellido.Text;
                string contrasenya = txtfContra.Text;
                if (contrasenya.Equals(txtfRepContra.Text))
                {
                    await crearCargaUsuario(nombre, apellido, contrasenya);
                    Close();
                }
                else
                {
                    txtfContra.Text = "";
                    txtfRepContra.Text = "";
                    MessageBox.Show("Las contraseñas no coinciden\nVuelva a introducir de nuevo las contraseñas", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            
        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
