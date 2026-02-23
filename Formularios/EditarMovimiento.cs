using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class EditarMovimiento : Form
    {
        private int cantidad;
        //private readonly InterfazOrigenDestino repositorio;
        public EditarMovimiento()
        {
            this.StartPosition = FormStartPosition.CenterParent; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
            //var opciones = new DbContextOptionsBuilder<AlmacenamientoContexto>()
            //    .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog = inventario_obra;Integrated Security=True;")
            //    .Options;

            //var contexto = new AlmacenamientoContexto(opciones);
            //repositorio = new RepositorioOrigenDestino(contexto);
        }

        private async void EditarMovimiento_Load(object sender, EventArgs e)
        {
            await cargarMercanciaInterfazAsync();
            await cargarOrigenDestinoInterfazAsync();
            cbNombre.Text = MiValorId.ValorCompartidoNomProd;
            cbOrg.Text = MiValorId.ValorCompartidoNomOrig;
            cbDest.Text = MiValorId.ValorCompartidoNomDest;
        }

        public async Task cargarMercanciaInterfazAsync()
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazMercancia interfaz = new RepositorioMercancia(contexto);

            var mercancias = await interfaz.ObtenerMercanciaId();

            cbNombre.SelectedIndexChanged -= cbNombre_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbNombre.DataSource = mercancias;
            cbNombre.DisplayMember = "Nombre";
            cbNombre.ValueMember = "Id";
            cbNombre.SelectedIndex = -1; // Selecionar el indice -1 para que no haya datos.El índice 0 contiene el primer dato
            cbNombre.SelectedIndexChanged += cbNombre_SelectedIndexChanged; // Activo de vuelta el evento para que funcione
        }
        public async Task cargarOrigenDestinoInterfazAsync()
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazOrigenDestino interfaz = new RepositorioOrigenDestino(contexto);

            var org = await interfaz.ObtenerNombreOrigen();
            var dest = await interfaz.ObtenerNombreDestino();

            cbOrg.SelectedIndexChanged -= cbOrgDest_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbOrg.DataSource = org;
            cbOrg.DisplayMember = "NombreOrigenDestino";
            cbOrg.ValueMember = "Id";
            cbOrg.SelectedIndex = -1; // Selecionar el indice -1 para que no haya datos.El índice 0 contiene el primer dato
            cbOrg.SelectedIndexChanged += cbOrgDest_SelectedIndexChanged; // Activo de vuelta el evento para que funcione

            cbDest.SelectedIndexChanged -= cbDest_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbDest.DataSource = dest;
            cbDest.DisplayMember = "NombreOrigenDestino";
            cbDest.ValueMember = "Id";
            cbDest.SelectedIndex = -1; // Selecionar el indice -1 para que no haya datos.El índice 0 contiene el primer dato
            cbDest.SelectedIndexChanged += cbDest_SelectedIndexChanged; // Activo de vuelta el evento para que funcione
        }

        public async Task cargarDetMerInterfazAsync()
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazDetMer interfaz = new RepositorioDetMer(contexto);

            var detMer = await interfaz.ObtenerDetMercancia(MiValorId.ValorCompartidoProd);

            MiValorId.ValorCompartidoDetMerId = detMer.FirstOrDefault()?.Id ?? 0; // Si existe asigno el id a la variable estática sino pues asigno 0
            Debug.WriteLine("Id encontrado: " + detMer.Count());
        }

        private void bAceptar_Click(object sender, EventArgs e)
        {
            //Debug.WriteLine("La fecha actual es: " + fechActual.getFechActual());
            if (string.IsNullOrEmpty(cbNombre.Text) || string.IsNullOrEmpty(cbOrg.Text) || string.IsNullOrEmpty(txtfCant.Text))
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                using (var contexto = new AlmacenamientoContexto())
                {

                    var mer = contexto.Mercancia.FirstOrDefault(m => m.Id == MiValorId.ValorCompartidoProd);  // Le asigno el id a mi variable estática
                    //contexto.Mercancia.Update(mer);
                    //contexto.SaveChanges();
                    //var mer = new Mercancia {Id = MiValorId.ValorCompartidoProd, Nombre = txtfNomMov.Text};
                    //var mer2 = new Mercancia { Id = MiValorId.ValorCompartidoProd, Nombre = txtfNomMov.Text }; //Cambio el nombre del producto
                    Debug.WriteLine("La cantidad usada: " + int.Parse(txtfCant.Text));
                    Debug.WriteLine("Las existencias de la tabla mercancia: " + mer.Existencias);

                    //Cojo la cantidad que tengo en mercancia y se la resto a la cantidad que introduce el usuario
                    cantidad = (int)(mer.Existencias - int.Parse(txtfCant.Text));
                    Debug.WriteLine("La cantidad restante: " + cantidad);

                    //Controlo los posibles casos que se pueden dar
                    if (int.Parse(txtfCant.Text) < mer.Existencias)
                    {
                        mer.Existencias = cantidad;
                    }
                    else if (int.Parse(txtfCant.Text) == mer.Existencias)
                    {
                        mer.Existencias = 0;
                        mer.SwControlExistencias = false;
                    }
                    else
                    {
                        MessageBox.Show($"La cantidad introducida supera a la que hay\nCantidad disponible: {mer.Existencias} ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtfCant.Text = " ";
                    }

                    Debug.WriteLine("Mi Id del producto es: " + MiValorId.ValorCompartidoProd + " Mi cantidad es: " + cantidad);
                    var detmer = new DetalleMercancium { Id = MiValorId.ValorCompartidoDetMerId, IdDetalleMercancia = mer.Id };
                    Debug.WriteLine("Mi Id del detalle del producto: " + MiValorId.ValorCompartidoDetMerId);
                    Debug.WriteLine("Mi Id origen: " + MiValorId.ValorCompartidoOrig);
                    Debug.WriteLine("Mi Id destino: " + MiValorId.ValorCompartidoDest);
                    Debug.WriteLine("Mi Id origen detalle movimiento: " + MiValorId.ValorCompartidoDetMov);

                    var det_Mov = new DetMovimiento
                    {
                        Id = MiValorId.ValorCompartidoDetMov, // Le asigno el id a mi variable estática
                        IdDetalleMovimiento = detmer.Id,
                        //El origen y el destino en este caso comparten el mismo id siempre
                        IdOrigen = MiValorId.ValorCompartidoOrig,// Le asigno el id a mi variable 
                        IdDestino = MiValorId.ValorCompartidoDest,// Le asigno el id a mi variable 
                        Cantidad = int.Parse(txtfCant.Text),
                        Fecha = DateOnly.Parse(MiValorId.ValorCompartidoFechaAntMov) // Le asigno el id a mi variable estática
                    };
                    contexto.DetMovimientos.Update(det_Mov);
                    contexto.SaveChanges();

                    // Le asigno los valores a todos los métotodos que son this.Nuev.. (Getter/Setter)
                    this.NuevoNombre = cbNombre.Text;
                    this.NuevaCantidad = txtfCant.Text;
                    this.NuevOrigen = cbOrg.Text;
                    this.NuevDestino = cbDest.Text;
                    this.DialogResult = DialogResult.OK;
                }
                Close();
            }

        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void cargarDatMov(string mov, string cant, string origen, string destino, string fecha)
        {
            cbNombre.Text = mov;// Le paso el nombre del producto de mi tabla al combobox
            txtfCant.Text = cant;// Le paso la cantidad de mi tabla al textbox
            cbOrg.Text = origen;// Le paso el nombre del origen de mi tabla al combobox
            cbDest.Text = destino;// Le paso el nombre del destino de mi tabla al combobox
            MiValorId.ValorCompartidoFechaAntMov = fecha; // Le paso la fecha de mi tabla a la variable estática
        }



        private async void cbNombre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNombre.SelectedIndex == -1) return; // si no hay selección

            var seleccion = cbNombre.SelectedItem as MercanciaDTO;
            if (seleccion == null) return;

            //Guardar el id seleccionado
            int idSelec = seleccion.Id;
            int existencias = seleccion.Existencias;
            MiValorId.ValorCompartidoProd = idSelec;
            MiValorId.ValorCompartidoExistencias = existencias;
            Debug.WriteLine("Id Selecionado comboBox Producto: " + MiValorId.ValorCompartidoProd);
            Debug.WriteLine("Las existencias comboBox Producto: " + existencias);

            await cargarDetMerInterfazAsync();
        }

        private void cbOrgDest_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        /*
         * Comprueba que los datos introducidos al salir del textBox cantidad
         * sean correctos, sino salta un warning
         */
        private void txtfCant_Leave(object sender, EventArgs e)
        {
            string entrada = txtfCant.Text;

            if (!entrada.All(char.IsDigit))
            {
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo categoría", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfCant.Text = "";
            }
        }

        private void cbOrg_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbOrg.SelectedIndex == -1) return; // si no hay selección

            var orgDestSeleccionado = cbOrg.SelectedItem as OrigenDestino;
            if (orgDestSeleccionado == null) return;

            //Guardar el id seleccionado
            int idSelec = orgDestSeleccionado.Id;
            MiValorId.ValorCompartidoOrig = idSelec;
            Debug.WriteLine("Id Selecionado comboBox Origen: " + MiValorId.ValorCompartidoOrig);
        }

        private void cbDest_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbOrg.SelectedIndex == -1) return; // si no hay selección

            var orgDestSeleccionado = cbOrg.SelectedItem as OrigenDestino;
            if (orgDestSeleccionado == null) return;

            //Guardar el id seleccionado
            int idSelec = orgDestSeleccionado.Id;
            MiValorId.ValorCompartidoDest = idSelec;
            Debug.WriteLine("Id Selecionado comboBox Destino: " + MiValorId.ValorCompartidoDest);
        }

        /*
         * Mis métodos getters y setters para guardar o reasignar el nuevo nombre
         */
        public string NuevoNombre { get; set; }
        public string NuevaCantidad { get; set; }
        public string NuevOrigen { get; set; }
        public string NuevDestino { get; set; }
    }
}
