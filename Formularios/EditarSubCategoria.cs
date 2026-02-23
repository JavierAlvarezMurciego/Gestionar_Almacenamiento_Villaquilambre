using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class EditarSubCategoria : Form
    {
        public EditarSubCategoria()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
        }

        private void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfSubCategoria.Text))
            {
                MessageBox.Show("El campo subcategoría no puede estar vacío", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                using (var contexto = new AlmacenamientoContexto())
                {
                    var cat = new TxFamilium { Id = MiValorId.ValorCompartidoCat };
                    var subCat = new TxSubfamilium
                    {
                        Id = MiValorId.ValorCompartidoSubCat, // Le asigno el id a mi variable estática
                        IdFamilia = cat.Id,
                        NombreSubfamilia = txtfSubCategoria.Text,
                    };

                    contexto.TxSubfamilia.Update(subCat);
                    contexto.SaveChanges();
                    this.NuevoNombreSubCategoria = txtfSubCategoria.Text; // Le asigno el valor al método NuevoNombreSubCategoria (Getter/Setter)
                    this.DialogResult = DialogResult.OK;
                }
                Close();
            }
                    
        }
        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void editarSubCategoria(string nom)
        {
            txtfSubCategoria.Text = nom; // Le paso el nombre de la subcategoría (subfamilia) de mi tabla al textbox
        }

        /*
         * Comprueba que los datos introducidos al salir del textBox subcategoría 
         * sean correctos, sino salta un warning
         */
        private void txtfSubCategoria_Leave(object sender, EventArgs e)
        {
            string entrada = txtfSubCategoria.Text;

            if (entrada == "")
            {
                MessageBox.Show("El campo subcategoría no puede estar vacío", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (!entrada.All(char.IsLetter))
                {
                    MessageBox.Show("Error! No se aceptan números ni símbolos en el campo subcategoría", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtfSubCategoria.Text = "";
                }
            }
        }

        /*
         * Mis métodos getters y setters para guardar o reasignar el nuevo nombre
         */
        public string NuevoNombreSubCategoria { get; set; }
    }
}
