using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;


namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class EditarCategoria : Form
    {
        public EditarCategoria()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
        }

        private void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfCategoria.Text))
            {
                MessageBox.Show("El campo categoría no puede estar vacío", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                using (var contexto = new AlmacenamientoContexto())
                {
                    var cat = new TxFamilium { Id = MiValorId.ValorCompartidoCat, NombreFamilia = txtfCategoria.Text };

                    contexto.TxFamilia.Update(cat);
                    contexto.SaveChanges();

                    this.NuevoNombreCategoria = txtfCategoria.Text; // Le asigno el valor al método NuevoNombreCategoria (Getter/Setter)
                    this.DialogResult = DialogResult.OK;
                }
                Close();
            }

        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
        public void editarCategoria(string nom)
        {
            txtfCategoria.Text = nom; // Le paso el nombre de la categoría (familia) de mi tabla al textbox
        }

        /*
        * Comprueba que los datos introducidos al salir del textBox categoría 
        * sean correctos, sino salta un warning
        */
        private void txtfCategoria_Leave(object sender, EventArgs e)
        {
            string entrada = txtfCategoria.Text;
            if (!entrada.All(char.IsLetter))
            {
                MessageBox.Show("Error! No se aceptan números ni símbolos en el campo categoría", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfCategoria.Text = "";
            }

        }

        public string NuevoNombreCategoria { get; set; }
    }
}
