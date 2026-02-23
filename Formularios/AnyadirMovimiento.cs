using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Gestionar_Almacen_Mejorado.Comunes;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class AnyadirMovimiento : Form
    {
        private FechActual fechaActual;
        private int cantidad;
        private DateTime fechaHora;
        private string nomNuevOrigen, nomNuevDestino;
        public AnyadirMovimiento()
        {
            this.StartPosition = FormStartPosition.CenterParent; // La ventana modal aparece en el centro de la pantalla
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
            cbCategoria.DisplayMember = "Existencias";
            cbCategoria.ValueMember = "Id";
            cbCategoria.SelectedIndex = -1; //Selecionar el indice -1 para que no haya datos. El índice 0 contiene el primer dato
            cbCategoria.SelectedIndexChanged += cbCategoria_SelectedIndexChanged; // Activo de vuelta el evento para que funcione
        }

        public async Task cargarSubFamiliaInterfazAsync(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazSubFamilia interfaz = new RepositorioSubFamilia(contexto);

            var subFamilias = await interfaz.ObtenerSubFamiliasPorFamilia(MiValorId.ValorCompartidoCat, filtro);

            cbSubCategoria.SelectedIndexChanged -= cbSubCategoria_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbSubCategoria.DataSource = subFamilias;
            cbSubCategoria.DisplayMember = "NombreSubFamilia";
            cbSubCategoria.ValueMember = "Id";
            cbSubCategoria.SelectedIndex = -1; //Selecionar el indice -1 para que no haya datos. El índice 0 contiene el primer dato
            cbSubCategoria.SelectedIndexChanged += cbSubCategoria_SelectedIndexChanged; // Activo de vuelta el evento para que funcione
        }
        public async Task cargarMercanciaInterfazAsync(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazMercancia interfaz = new RepositorioMercancia(contexto);

            var mercancias = await interfaz.ObtenerMercanciasPorSubcategoria(MiValorId.ValorCompartidoSubCat, filtro);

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

            cbOrg.SelectedIndexChanged -= cbOrg_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbOrg.DataSource = org;
            cbOrg.DisplayMember = "NombreOrigenDestino";
            cbOrg.ValueMember = "Id";
            cbOrg.SelectedIndex = -1; // Selecionar el indice -1 para que no haya datos.El índice 0 contiene el primer dato
            cbOrg.SelectedIndexChanged += cbOrg_SelectedIndexChanged; // Activo de vuelta el evento para que funcione

            cbDest.SelectedIndexChanged -= cbDest_SelectedIndexChanged; // Desactivo temporalmente el evento para evitar errores
            cbDest.DataSource = dest;
            cbDest.DisplayMember = "NombreOrigenDestino";
            cbDest.ValueMember = "Id";
            cbDest.SelectedIndex = -1; // Selecionar el indice -1 para que no haya datos.El índice 0 contiene el primer dato
            cbDest.SelectedIndexChanged += cbDest_SelectedIndexChanged; // Activo de vuelta el evento para que funcione
        }

        public async Task anyadirOrigen(string nombreOrigen = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazOrigenDestino interfaz = new RepositorioOrigenDestino(contexto);

            var org = await interfaz.AnyadirNombreOrigen(nombreOrigen);
            MiValorId.ValorCompartidoOrig = org.Id; // Le asigno el id a mi variable estática
            Debug.WriteLine("Nuevo ID generado para origen: " + org.Id);
        }
        public async Task anyadirDestino(string nombreDestino = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazOrigenDestino interfaz = new RepositorioOrigenDestino(contexto);

            var dest = await interfaz.AnyadirNombreDestino(nombreDestino);
            MiValorId.ValorCompartidoDest = dest.Id; // Le asigno el id a mi variable estática
            Debug.WriteLine("Nuevo ID generado para destino: " + dest.Id);
        }

        public async Task cargarDetMerInterfazAsync()
        {
            var fabrica = new FabricaAlmacenamientoContexto();
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazDetMer interfaz = new RepositorioDetMer(contexto);

            var detMer = await interfaz.ObtenerDetMercancia(MiValorId.ValorCompartidoProd);

            MiValorId.ValorCompartidoDetMerId = detMer.FirstOrDefault()?.Id ?? 0;
            Debug.WriteLine("Id encontrado: " + detMer.Count());

        }

        private async void AnyadirMovimiento_Load(object sender, EventArgs e)
        {
            fechaActual = new FechActual(); // Me da igual ponerlo aquí que en el constructor
            await cargarFamiliaInterfazAsync();
            await cargarOrigenDestinoInterfazAsync();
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
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo cantidad", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfCant.Text = "";
            }

        }
        private void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbCategoria.Text) || string.IsNullOrEmpty(cbSubCategoria.Text) || string.IsNullOrEmpty(cbSubCategoria.Text) || string.IsNullOrEmpty(cbNombre.Text)
                || string.IsNullOrEmpty(cbOrg.Text) || txtfCant.Text.IsNullOrEmpty())
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                //Quitar el using y cambiarlo por asincrono
                using (var contexto = new AlmacenamientoContexto())
                {
                    var mer = contexto.Mercancia.FirstOrDefault(m => m.Id == MiValorId.ValorCompartidoProd);           
                    Debug.WriteLine("La cantidad usada: " + int.Parse(txtfCant.Text));

                    //Cojo la cantidad que tengo en mercancia y se la resto a la cantidad que introduce el usuario
                    cantidad = (int)(mer.Existencias - int.Parse(txtfCant.Text));
                    Debug.WriteLine("La cantidad restante: " + cantidad);
                    Debug.WriteLine("Las existencias de la tabla mercancia: " + mer.Existencias);

                    //Controlo los posibles casos que se pueden dar
                    if (int.Parse(txtfCant.Text) == mer.Existencias)
                    {
                        mer.Existencias = 0;
                        mer.SwControlExistencias = false;
                    }

                    if (int.Parse(txtfCant.Text) <= mer.Existencias)
                    {
                        mer.Existencias = cantidad;
                        Debug.WriteLine("La cantidad restante: " + cantidad);
                        
                        contexto.SaveChanges(); //Actualizar la base de datos para guardar la cantidad restante de las existencias

                        var detMer = new DetalleMercancium { Id = MiValorId.ValorCompartidoDetMerId, IdDetalleMercancia = mer.Id };
                        Debug.WriteLine("Detalle Mercancia: " + detMer.Id + " Id Detalle Mercancia: " + MiValorId.ValorCompartidoDetMerId);

                        var org = new OrigenDestino { Id = MiValorId.ValorCompartidoOrig, IdTipoOrigenDestino = 1, NombreOrigenDestino = cbOrg.Text }; // Le asigno siempre 1 para cuando es el origen
                        var dest = new OrigenDestino { Id = MiValorId.ValorCompartidoDest, IdTipoOrigenDestino = 2, NombreOrigenDestino = cbOrg.Text }; // Le asigno siempre 2 para cuando es el destino

                        var mov = new DetMovimiento
                        {
                            IdDetalleMovimiento = detMer.Id,
                            //El origen y el destino en este caso comparten el mismo id siempre
                            IdOrigen = org.Id, // Le asigno el id 
                            IdDestino = dest.Id, // Le asigno el id 
                            Cantidad = int.Parse(txtfCant.Text),
                            Fecha = DateOnly.Parse(fechaActual.getFechActual()), // Le paso la fecha actual
                            SwControlBorrado = false
                        };
                        contexto.DetMovimientos.Add(mov);
                        contexto.SaveChanges();

                        string cambioRealizado = $"Se añadio el movimiento: " + cbNombre.Text;
                        var histMov = new HistorialMov
                        {
                            IdUsuario = MiValorId.ValorCompartidoIdUsuario, // El usuario que haya ingresado
                            IdMovimiento = mov.Id, //Al hacer esto cojo el Id autoincremental
                            FechaHora = fechaHora, // Le paso la fecha y las horas, minutos y segundos actuales
                            Cambios = cambioRealizado
                        };
                        contexto.HistorialMovs.Add(histMov);
                        contexto.SaveChanges();

                        // Le asigno los valores a todos los métotodos que son this.Nuev.. (Getter/Setter)
                        //Esto lo hago para actualizar con los nuevos datos de los campos la UI
                        this.NuevoNombreProducto = cbNombre.Text;
                        this.NuevaCantExistencia = txtfCant.Text;
                        this.NuevoOrigen = cbOrg.Text;
                        this.NuevoDestino = cbDest.Text;
                        this.NuevaFechaActual = DateOnly.Parse(fechaActual.getFechActual());
                        this.DialogResult = DialogResult.OK;

                        Close();
                    }
                    else
                    {
                        MessageBox.Show($"La cantidad introducida supera a la que hay\nCantidad disponible: {mer.Existencias} ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtfCant.Text = " ";
                    }
                }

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
            MiValorId.ValorCompartidoCat = idSelec;
            Debug.WriteLine("Id Selecionado comboBox categoría: " + MiValorId.ValorCompartidoCat);

            //Limpiar
            cbSubCategoria.DataSource = null;
            cbSubCategoria.Items.Clear();
            cbNombre.DataSource = null;
            cbNombre.Items.Clear();

            //Cargar
            await cargarSubFamiliaInterfazAsync();
        }

        private async void cbSubCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSubCategoria.SelectedIndex == -1) return; // si no hay selección

            var subFamSeleccionada = cbSubCategoria.SelectedItem as SubFamiliaDTO;
            if (subFamSeleccionada == null) return;

            //Guardar el id seleccionado
            int idSelec = subFamSeleccionada.Id;
            MiValorId.ValorCompartidoSubCat = idSelec;
            Debug.WriteLine("Id Selecionado comboBox Subcategoría: " + MiValorId.ValorCompartidoSubCat);

            //Limpiar
            cbNombre.DataSource = null;
            cbNombre.Items.Clear();

            //Cargar
            await cargarMercanciaInterfazAsync();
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

            int idSelec = orgDestSeleccionado.Id;
            MiValorId.ValorCompartidoDest = idSelec;
            Debug.WriteLine("Id Selecionado comboBox Destino: " + MiValorId.ValorCompartidoDest);
        }


        private void cbOrg_TextUpdate(object sender, EventArgs e)
        {
            if (cbOrg.SelectedIndex == -1)
            {
                nomNuevOrigen = cbOrg.Text; // Le asigno valor para cuando cambie el texto
            }
        }

        private void cbDest_TextUpdate(object sender, EventArgs e)
        {
            if (cbDest.SelectedIndex == -1)
            {
                nomNuevDestino = cbDest.Text; // Le asigno valor para cuando cambie el texto
            }
        }

        private async void cbOrg_Leave(object sender, EventArgs e)
        {
            if (cbOrg.SelectedIndex == -1)
            {
                bool existe = false;

                if (string.IsNullOrEmpty(cbOrg.Text))
                {
                    MessageBox.Show($"El campo origen no puede estar vacío, por favor clicke el recuadro y seleccione una opción del origen o bien escriba el nombre de un origen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    foreach (var item in cbOrg.Items)
                    {
                        if (item is OrigenDestino org)
                        {
                            // Comparo el valor escrito por el usuario para que no se me repita el nombre con los que hay en la lista
                            if (!org.NombreOrigenDestino.Equals(nomNuevOrigen, StringComparison.OrdinalIgnoreCase))
                            {
                                existe = true;
                                break;
                            }
                            //Debug.WriteLine("La colección de items es: " + org.NombreOrigenDestino);
                        }
                    }

                    if (!existe)
                    {
                        await anyadirOrigen(nomNuevOrigen);
                        Debug.WriteLine("El nombre del nuevo origen es: " + nomNuevOrigen);
                    }
                    else
                    {
                        MessageBox.Show($"El nombre {nomNuevOrigen} ya existe dentro de este recuadro origen, por favor clicke el recuadro y seleccionelo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cbOrg.Text = "";
                    }
                }
            }
        }

        private async void cbDest_Leave(object sender, EventArgs e)
        {
            if (cbDest.SelectedIndex == -1)
            {
                bool existe = false;

                if (string.IsNullOrEmpty(cbDest.Text))
                {
                    MessageBox.Show($"El campo destino no puede estar vacío, por favor clicke el recuadro y seleccione una opción del destino o bien escriba el nombre de un destino", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    foreach (var item in cbDest.Items)
                    {
                        if (item is OrigenDestino dest)
                        {
                            // Comparo el valor escrito por el usuario para que no se me repita el nombre con los que hay en la lista
                            if (!dest.NombreOrigenDestino.Equals(nomNuevDestino, StringComparison.OrdinalIgnoreCase))
                            {
                                existe = true;
                                break;
                            }
                            //Debug.WriteLine("La colección de items es: " + dest.NombreOrigenDestino);
                        }
                    }
                    if (!existe)
                    {
                        await anyadirDestino(nomNuevDestino);
                        Debug.WriteLine("El nombre del nuevo origen es: " + nomNuevDestino);
                    }
                    else
                    {
                        MessageBox.Show($"El nombre {nomNuevDestino} ya existe dentro de este recuadro destino, por favor clicke el recuadro y seleccionelo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cbDest.Text = "";
                    }
                }
            }
        }


        /*
         * Mis métodos getters y setters para guardar o reasignar el nuevo nombre y la nueva fecha
         */
        public string NuevoNombreProducto { get; set; }
        public string NuevaCantExistencia { get; set; }
        public string NuevoOrigen { get; set; }
        public string NuevoDestino { get; set; }
        public DateOnly NuevaFechaActual { get; set; }
    }
}
