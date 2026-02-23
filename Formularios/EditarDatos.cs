using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using System.Diagnostics;


namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class EditarDatos : Form
    {
        public EditarDatos()
        {
            this.StartPosition = FormStartPosition.CenterParent; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();

        }
        private async void EditarDatos_Load(object sender, EventArgs e)
        {
            await cargarTipUnid();
        }
        public async Task cargarTipUnid()
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazTipUnidad interfaz = new RepositorioTipUnid(contexto);

            var tipUnid = await interfaz.ObtenerTipoUnidad();

            cbTipUni.SelectedIndexChanged -= cbTipUni_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbTipUni.DataSource = tipUnid;
            cbTipUni.DisplayMember = "NombreUnidad";
            cbTipUni.ValueMember = "Id";
            cbTipUni.SelectedIndex = -1; //Selecionar el indice -1 para que no haya datos. El índice 0 contiene el primer dato
            cbTipUni.SelectedIndexChanged += cbTipUni_SelectedIndexChanged; // Activo de vuelta el evento para que funcione
        }

        /*
         * Comprueba que los datos introducidos al salir del textBox nombre
         * sean correctos, sino salta un warning
         */

        private void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfNom.Text) || string.IsNullOrEmpty(txtfDescripcion.Text)
                || string.IsNullOrEmpty(txtfControlStock.Text) || string.IsNullOrEmpty(cbTipUni.Text))
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {

                using (var contexto = new AlmacenamientoContexto())
                {
                    var cat = new TxFamilium { Id = MiValorId.ValorCompartidoCat };
                    var subCat = new TxSubfamilium { Id = MiValorId.ValorCompartidoSubCat, IdFamilia = cat.Id };

                    var unid = new TxTiposUnidade { Id = MiValorId.ValorCompartidoUnid }; 

                    var prod = new Mercancium
                    {
                        Id = MiValorId.ValorCompartidoProd, // Le asigno el id a mi variable estática
                        IdTipoMercancia = subCat.Id,
                        IdUnidad = unid.Id,
                        Nombre = txtfNom.Text,
                        Existencias = int.Parse(txtfControlStock.Text),
                    };

                    //var detMer = new DetalleMercancia
                    //{
                    //    IdDetalleMercancia = prod.Id,
                    //    Nombre = txtfDescripcion.Text
                    //};

                    // He tenido que hacerlo así para guardar el texto y evitar hacer el Update de detMer 
                    var detMer = contexto.DetalleMercancia
                     .FirstOrDefault(d => d.IdDetalleMercancia == prod.Id);
                    detMer.Nombre = txtfDescripcion.Text; 

                    contexto.Mercancia.Update(prod);
                    contexto.SaveChanges();

                    //--------------------------------------------------------------------------------------------------------------------------------------------------
                    //contexto.DetalleMercancia.Update(detMer); //ESTE UPTDATE ME ESTABA REPITIENDO EL PRODDUCTO AL EDITARLO PORQUE YA TENÍA EL OTRO UPDATE DE MERCANCIA
                    //contexto.SaveChanges();
                    //--------------------------------------------------------------------------------------------------------------------------------------------------

                    Debug.WriteLine("Texto real devuelto: [" + cbTipUni.Text + "]");
                    Debug.WriteLine("Item real: [" + (cbTipUni.SelectedItem as TxTiposUnidade)?.NombreUnidad + "]");

                    //Le asigno los valores a todos los métotodos que son this.Nuev.. (Getter/Setter)
                    this.NuevoNombreProducto = txtfNom.Text;
                    this.NuevaDescripcion = txtfDescripcion.Text;
                    this.NuevaCantExistencia = txtfControlStock.Text;
                    this.NuevaUnidad = cbTipUni.Text;
                    //Debug.WriteLine("Unidad " + this.NuevaUnidad);
                    this.DialogResult = DialogResult.OK;
                }
                Close();
            }

        }
        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void editarProducto(string nom, string des, string contStock, string tipUni) //string tipUni
        {
            txtfNom.Text = nom; // Le paso el nombre del producto (mercancia) de mi tabla al textbox
            txtfDescripcion.Text = des; // Le paso el nombre del producto (mercancia) de mi tabla al textbox
            txtfControlStock.Text = contStock; // Le paso el nombre del producto (mercancia) de mi tabla al textbox
            cbTipUni.SelectedItem = tipUni; // Le paso el nombre del producto (mercancia) de mi tabla al comboboxs
        }

        private void cbTipUni_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTipUni.SelectedIndex == -1) return; // si no hay selección 

            var tipUnidad = cbTipUni.SelectedItem as TxTiposUnidade;
            if (tipUnidad == null) return;

            //Guardar el id seleccionado
            int idSelec = tipUnidad.Id;
            MiValorId.ValorCompartidoUnid = idSelec; // Le asigno el id a mi variable estática
            Debug.WriteLine("Id Selecionado comboBox Tipo Unidad: " + MiValorId.ValorCompartidoUnid);
        }

        private void txtfNom_Leave(object sender, EventArgs e)
        {
            string entrada = txtfNom.Text;

            if (entrada == "")
            {
                MessageBox.Show("El campo nombre no puede estar vacío", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (!entrada.All(char.IsLetter))
                {
                    MessageBox.Show("Error! No se aceptan números ni símbolos en el campo nombre", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtfNom.Text = "";
                }
            }
        }

        /*
         * Comprueba que los datos introducidos al salir del textBox descripción
         * sean correctos, sino salta un warning
         */
        private void txtfDescripcion_Leave(object sender, EventArgs e)
        {
            string entrada = txtfDescripcion.Text;

            if (entrada == "")
            {
                MessageBox.Show("El campo descripción no puede estar vacío", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (!entrada.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    MessageBox.Show("Error! No se aceptan números ni símbolos en el campo nombre", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtfDescripcion.Text = "";
                }
            }
        }

        /*
         * Comprueba que los datos introducidos al salir del textBox controlStock
         * sean correctos, sino salta un warning
         */
        private void txtControlStock_Leave(object sender, EventArgs e)
        {
            string entrada = txtfControlStock.Text;

            if (entrada == "")
            {
                MessageBox.Show($"El campo Control Stock no puede estar vacío", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (!entrada.All(char.IsDigit))
                {
                    MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo Control Stock", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtfControlStock.Text = "";
                }

            }
        }

        
        /*
         * Mis métodos getters y setters para guardar o reasignar el nuevo nombre
         */
        public string NuevoNombreProducto { get; set; }
        public string NuevaDescripcion { get; set; }
        public string NuevaCantExistencia { get; set; }
        public string NuevaUnidad { get; set; }

    }
}
