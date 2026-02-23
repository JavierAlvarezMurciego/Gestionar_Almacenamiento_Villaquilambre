using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class AnyadirCategoria : Form
    {
        private DateTime fechaHora;
        public AnyadirCategoria()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
            fechaHora = DateTime.Now;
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
                    // El  Sw_ControlBorrado siempre en false para que se me muestren los datos en la ui
                    var cat = new TxFamilium { NombreFamilia= txtfCategoria.Text, SwControlBorrado = false };
                    contexto.TxFamilia.Add(cat); // Creo una nueva familia con todos sus campos incluido el ID (autoincremetal)
                    contexto.SaveChanges();

                    string cambioRealizado = $"Se añadio la categoría: " + txtfCategoria.Text;

                    // Guardo los datos nuevos que se han hecho en el historial
                    var histCat = new HistorialFam
                    {
                        IdUsuario = MiValorId.ValorCompartidoIdUsuario,  // El usuario que haya ingresado
                        IdFamilia = cat.Id, // Al hacer esto cojo el Id autoincremental de la categoría (familia)
                        FechaHora = fechaHora, // Le paso la fecha y las horas, minutos y segundos actuales
                        Cambios = cambioRealizado
                    };
                    contexto.HistorialFams.Add(histCat);
                    contexto.SaveChanges(); 

                    this.NuevaCategoria = txtfCategoria.Text; // Le asigno el valor al método NuevaCategoria (Getter/Setter)
                    this.DialogResult = DialogResult.OK;
                }
                Close();
            }

        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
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

        /*
         * Mis métodos getters y setters para guardar o reasignar el nuevo nombre
         */
        public string NuevaCategoria { get; set; }
    }
}
