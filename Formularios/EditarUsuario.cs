using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class EditarUsuario : Form
    {
        public EditarUsuario()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
        }

        private void EditarUsuario_Load(object sender, EventArgs e)
        {

        }

        private void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfNombre.Text) || string.IsNullOrEmpty(txtfApellido.Text))
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                using (var contexto = new AlmacenamientoContexto())
                {
                    // Falta asignar el valor que ya tenía la contraseña, ahora mismo asigno null
                    var usuario = new Usuario {Id =  MiValorId.ValorCompartidoIdUsuario, Nombre = txtfNombre.Text, Apellido = txtfApellido.Text, SwAdministrador = false};

                    contexto.Usuarios.Update(usuario);
                    contexto.SaveChanges();

                    this.NuevoNombreUsuario = txtfNombre.Text; // Le asigno el valor al método NuevoNombreUsuario (Getter/Setter)
                    this.NuevoApellidoUsuario = txtfApellido.Text; // Le asigno el valor al método NuevoApellidoUsuario (Getter/Setter)
                    this.DialogResult = DialogResult.OK;
                }
                Close();
            }
        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void editarUsuario(string nom, string ap)
        {
            txtfNombre.Text = nom; // Le paso el nombre del usuario de mi tabla al textbox
            txtfApellido.Text = ap; // Le paso el apellido del usuario de mi tabla al textbox
        }

        public string NuevoNombreUsuario { get; set; }
        public string NuevoApellidoUsuario { get; set; }
    }
}
