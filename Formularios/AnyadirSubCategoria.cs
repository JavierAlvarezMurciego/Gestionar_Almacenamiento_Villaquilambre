using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using System.Diagnostics;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class AnyadirSubCategoria : Form
    {
        private DateTime fechaHora;
        public AnyadirSubCategoria()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
            fechaHora = DateTime.Now;
        }
        public async Task cargarFamiliaInterfazAsync(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazFamilia interfaz = new RepositorioFamilia(contexto);

            var familias = await interfaz.ObtenerFamilia(filtro);

            cbCategoria.SelectedIndexChanged -= cbCategoria_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbCategoria.DataSource = familias;// Hacerlo así sin el ToList ya que me asignaría por defecto el valor
            cbCategoria.DisplayMember = "NombreFamilia";
            cbCategoria.ValueMember = "Id";
            cbCategoria.Text = "";
            cbCategoria.SelectedIndexChanged += cbCategoria_SelectedIndexChanged; // Activo de vuelta el evento para que funcione         
        }

        private async void AnyadirSubCategoria_Load(object sender, EventArgs e)
        {
            await cargarFamiliaInterfazAsync();
            cbCategoria.SelectedIndex = -1;
            cbCategoria.Text = MiValorId.ValorCompartidoNomCat;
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
                    Debug.WriteLine("El id Seleccionado en Categoría de Subcategoría: " + int.Parse(MiValorId.ValorCompartidoCat.ToString()));
                    Debug.WriteLine("El id Seleccionado en Categoría: " + MiValorId.ValorCompartidoCat);

                    var subCat = new TxSubfamilium
                    {
                        IdFamilia = MiValorId.ValorCompartidoCat, // Le asigno el id a mi variable estática
                        NombreSubfamilia = txtfSubCategoria.Text,
                        SwControlBorrado = false
                    };
                    contexto.TxSubfamilia.Add(subCat);
                    contexto.SaveChanges();

                    string cambioRealizado = $"Se añadio la subcategoría: " + txtfSubCategoria.Text;
                    var histSubCat = new HistorialSubfam
                    {
                        IdUsuario = MiValorId.ValorCompartidoIdUsuario, // El usuario que haya ingresado
                        IdSubfamilia = subCat.Id, //Al hacer esto cojo el Id autoincremental
                        FechaHora = fechaHora, // Le paso la fecha y las horas, minutos y segundos actuales
                        Cambios = cambioRealizado
                    };
                    contexto.HistorialSubfams.Add(histSubCat);
                    contexto.SaveChanges();

                    this.NuevaSubCategoria = txtfSubCategoria.Text; // Le asigno el valor al método NuevaSubCategoria (Getter/Setter)
                    DialogResult = DialogResult.OK;
                }
                Close();
            }
        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCategoria.SelectedIndex == -1) return; // si no hay selección

            var familiaSeleccionada = cbCategoria.SelectedItem as TxFamilium;
            if (familiaSeleccionada == null) return;

            //Guardar el id seleccionado
            int idSelec = familiaSeleccionada.Id;
            MiValorId.ValorCompartidoCat = idSelec; // Le asigno el id de a mi variable estática
            Debug.WriteLine("Id Selecionado comboBox categoría: " + MiValorId.ValorCompartidoCat);
        }

        public string NuevaSubCategoria { get; set; }
    }
}
