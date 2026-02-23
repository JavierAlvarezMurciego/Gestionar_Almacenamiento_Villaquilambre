using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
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
    public partial class AnyadirDatos : Form
    {
        private DateTime fechaHora;
        private string nomTipUnid;
        public AnyadirDatos()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            fechaHora = DateTime.Now;
            InitializeComponent();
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
            cbCategoria.DisplayMember = "Existencias";
            cbCategoria.ValueMember = "Id";
            cbCategoria.Text = "";
            cbCategoria.SelectedIndexChanged += cbCategoria_SelectedIndexChanged; // Activo de vuelta el evento para que funcione         
        }

        public async Task cargarSubFamiliaInterfazAsync(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazSubFamilia interfaz = new RepositorioSubFamilia(contexto);

            var subFamilias = await interfaz.ObtenerSubFamiliasPorFamilia(MiValorId.ValorCompartidoCat, filtro);

            cbSubcategoria.SelectedIndexChanged -= cbSubCategoria_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbSubcategoria.DataSource = subFamilias;
            cbSubcategoria.DisplayMember = "NombreSubFamilia";
            cbSubcategoria.ValueMember = "Id";
            cbSubcategoria.SelectedIndex = -1; //Selecionar el indice -1 para que no haya datos. El índice 0 contiene el primer dato
            cbSubcategoria.Text = MiValorId.ValorCompartidoNomSubCat;
            cbSubcategoria.SelectedIndexChanged += cbSubCategoria_SelectedIndexChanged; // Activo de vuelta el evento para que funcione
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
        private async Task anyadirTipoUnidad(string tipUni = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazTipUnidad interfaz = new RepositorioTipUnid(contexto);

            var mercancias = await interfaz.AnyadirTipoUnidad(tipUni);
        }
        private async Task eliminarTipoUnidad()
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazTipUnidad interfaz = new RepositorioTipUnid(contexto);

            int id = (int)cbTipUni.SelectedValue;
            await interfaz.EliminarTipoUnidad(id);
            var listaActTipUnid = await interfaz.ObtenerTipoUnidad();

            cbTipUni.SelectedIndexChanged -= cbTipUni_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbTipUni.DataSource = listaActTipUnid;
            cbTipUni.DisplayMember = "NombreUnidad";
            cbTipUni.ValueMember = "Id";
            cbTipUni.SelectedIndex = -1; //Selecionar el indice -1 para que no haya datos. El índice 0 contiene el primer dato
            cbTipUni.SelectedIndexChanged += cbTipUni_SelectedIndexChanged; // Activo de vuelta el evento para que funcione
        }
        private async void AnyadirDatos_Load(object sender, EventArgs e)
        {
            cbSubcategoria.Text = "";
            await cargarFamiliaInterfazAsync();
            await cargarTipUnid();
            cbCategoria.SelectedIndex = -1;
            cbCategoria.Text = MiValorId.ValorCompartidoNomCat;
        }
        private void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbCategoria.Text) || string.IsNullOrEmpty(cbSubcategoria.Text) || string.IsNullOrEmpty(txtfNomNew.Text)
                || string.IsNullOrEmpty(txtfDescripcionNew.Text) || string.IsNullOrEmpty(txtNumSerie.Text)
                || string.IsNullOrEmpty(txtfControlStockNew.Text) || string.IsNullOrEmpty(cbTipUni.Text))
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                using (var contexto = new AlmacenamientoContexto())
                {

                    if (!int.TryParse(txtfControlStockNew.Text, out int existencias))
                    {
                        MessageBox.Show("Por favor, ingresa un número válido para las existencias.");
                    }

                    // El  Sw_ControlBorrado siempre en false para que se me muestren los datos en la ui
                    var mercancia = new Mercancium
                    {
                        IdTipoMercancia = MiValorId.ValorCompartidoSubCat, // Le asigno el id a mi variable estática
                        IdUnidad = MiValorId.ValorCompartidoUnid, // Le asigno el id a mi variable estática
                        Nombre = txtfNomNew.Text,
                        SwControlExistencias = true,
                        Existencias = existencias,
                        SwControlBorrado = false
                    };

                    contexto.Mercancia.Add(mercancia);
                    contexto.SaveChanges();

                    int idMercancia = mercancia.Id;
                    MiValorId.ValorCompartidoProd = idMercancia; // Le asigno el id a mi variable estática
                    Debug.WriteLine("El valor compartido del id del producto es: " + MiValorId.ValorCompartidoProd);

                    var dmer = new DetalleMercancium { IdDetalleMercancia = mercancia.Id, Nombre = txtfDescripcionNew.Text, NumeroDeSerie = txtNumSerie.Text, SwControlBorrado = false };
                    contexto.DetalleMercancia.Add(dmer);
                    contexto.SaveChanges();

                    // Le asigno los valores a todos los métotodos que son this.Nuev.. (Getter/Setter)
                    this.NuevoNombreProducto = txtfNomNew.Text;
                    this.NuevaDescripcion = txtfDescripcionNew.Text;
                    this.NuevaCantExistencia = txtfControlStockNew.Text;
                    this.NuevaUnidad = cbTipUni.Text;
                    this.DialogResult = DialogResult.OK;
                }
                Close();
            }
        }
        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void cbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCategoria.SelectedIndex == -1) return; // si no hay selección

            var familiaSeleccionada = cbCategoria.SelectedItem as TxFamilium;
            if (familiaSeleccionada == null) return;

            //Guardar el id seleccionado
            int idSelec = familiaSeleccionada.Id;
            MiValorId.ValorCompartidoCat = idSelec; // Le asigno el id de a mi variable estática
            Debug.WriteLine("Id Selecionado comboBox categoría: " + MiValorId.ValorCompartidoCat);

            //Limpiar los datos de subcategoría
            cbSubcategoria.DataSource = null;
            cbSubcategoria.Items.Clear();
            //Cargar los datos de subcategoría
            await cargarSubFamiliaInterfazAsync();
        }

        private void cbSubCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSubcategoria.SelectedIndex == -1) return; // si no hay selección

            var subFamSeleccionada = cbSubcategoria.SelectedItem as SubFamiliaDTO;
            if (subFamSeleccionada == null) return;

            //Guardar el id seleccionado
            int idSelec = subFamSeleccionada.Id;
            MiValorId.ValorCompartidoSubCat = idSelec; // Le asigno el id de a mi variable estática
            Debug.WriteLine("Id Selecionado comboBox Subcategoría: " + MiValorId.ValorCompartidoSubCat);

        }

        private void cbTipUni_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTipUni.SelectedIndex == -1) return; // si no hay selección

            var tipUnidad = cbTipUni.SelectedItem as TxTiposUnidade;
            if (tipUnidad == null) return;

            //Guardar el id seleccionado
            int idSelec = tipUnidad.Id;
            MiValorId.ValorCompartidoUnid = idSelec; // Le asigno el id de a mi variable estática
            Debug.WriteLine("Id Selecionado comboBox Subcategoría: " + MiValorId.ValorCompartidoUnid);
        }

        /*
         * Comprueba que los datos introducidos al salir del textBox nombre
         * sean correctos, sino salta un warning
         */
        private void txtfNomNew_Leave(object sender, EventArgs e)
        {
            string entrada = txtfNomNew.Text;
            if (!entrada.All(c => char.IsLetter(c) || char.IsWhiteSpace(c))) // Falta poner que el caracter acepte espacio en blanco
            {
                MessageBox.Show("Error! No se aceptan números ni símbolos en el campo nombre", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfNomNew.Text = ""; // Limpiar el texto 
            }
        }

        /*
         * Comprueba que los datos introducidos al salir del textBox controlStock
         * sean correctos, sino salta un warning
         */
        private void txtfControlStockNew_Leave(object sender, EventArgs e)
        {
            string entrada = txtfControlStockNew.Text;
            if (!entrada.All(char.IsNumber))
            {
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo nombre", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfControlStockNew.Text = "";
            }
        }

        private void cbTipUni_TextUpdate(object sender, EventArgs e)
        {
            if (cbTipUni.SelectedIndex == -1)
            {
                nomTipUnid = cbTipUni.Text;
            }
        }

        private async void cbTipUni_Leave(object sender, EventArgs e)
        {
            if (cbTipUni.SelectedIndex == -1)
            {
                bool existe = false;

                foreach (var item in cbTipUni.Items)
                {
                    if (item is TxTiposUnidade tipUnid)
                    {
                        // Comparo el valor escrito por el usuario para que no se me repita el nombre con los que hay en la lista
                        if (tipUnid.NombreUnidad.Equals(nomTipUnid, StringComparison.OrdinalIgnoreCase))
                        {
                            existe = true;
                            break;
                        }
                        else
                        {
                            break;
                        }
                        //Debug.WriteLine("La colección de items de unidad es: " + tipUnid.NombreUnidad);
                    }
                }

                if (!existe)
                {
                    await anyadirTipoUnidad(nomTipUnid);
                    Debug.WriteLine("El nombre del nuevo origen es: " + nomTipUnid);
                }
                else
                {
                    MessageBox.Show($"El nombre {nomTipUnid} ya existe dentro de este recuadro tipo de unidad, por favor clicke el recuadro y seleccionelo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbTipUni.Text = "";
                }
            }
        }

        private void cbTipUni_MouseDown(object sender, MouseEventArgs e)
        {
            // De momento no lo utilizo
            if (e.Button == MouseButtons.Right)
            {
                int altItem = cbTipUni.ItemHeight;
                int index = e.Y / altItem;

                if (index >= 0 && index < cbTipUni.Items.Count)
                {
                    cbTipUni.SelectedIndex = index;
                }
            }
        }

        private async void ctMenu_Click(object sender, EventArgs e)
        {
            // De momento no lo utilizo
            if (cbTipUni.SelectedItem == null)
            {
                return;
            }
            await eliminarTipoUnidad();
        }

        private void txtfNomNew_KeyDown(object sender, KeyEventArgs e)
        {
            intro(sender, e);
        }

        private void txtfDescripcionNew_KeyDown(object sender, KeyEventArgs e)
        {
            intro(sender, e);
        }

        private void txtNumSerie_KeyDown(object sender, KeyEventArgs e)
        {
            intro(sender,e);
        }

        private void txtfControlStockNew_KeyDown(object sender, KeyEventArgs e)
        {
            intro(sender, e);
        }

        private void intro(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.SelectNextControl((Control)sender, true, true, true, true);
                e.Handled = true;
                e.SuppressKeyPress = true;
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
