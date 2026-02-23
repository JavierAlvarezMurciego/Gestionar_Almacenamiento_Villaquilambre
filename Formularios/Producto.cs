using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Formularios;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Diagnostics;

namespace Gestionar_Almacen_Mejorado
{
    public partial class Producto : Form
    {
        public int? idSubCatSeleccionada = null, idCatSeleccionada = null;
        public int idCat, idSubCat, idProd, idUnid;
        public string? nombre, des, controlStock, tipUni, nomCat;
        private DateTime fechaHora;

        //private string textoActual = "";
        //private int ultimaX = -1, ultimaY = -1;
        //private ToolTip toolTip = new ToolTip();
        private string nivelActual = "";
        public Producto()
        {
            InitializeComponent();
            fechaHora = DateTime.Now;
            txtfBuscar.PlaceholderText = "Buscar producto"; // Texto orientativo que aparece en el textbox y se quita cuando vas a meter datos
            cbFiltrado.SelectedIndex = 0;
        }
        public async Task cargarFamiliaInterfazAsync(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazFamilia interfaz = new RepositorioFamilia(contexto);

            var familias = await interfaz.ObtenerFamilia(filtro);

            dtCategoria.Rows.Clear();
            dtSubCategoria.Rows.Clear();
            dtProducto.Rows.Clear();

            foreach (var familia in familias)
            {
                dtCategoria.Rows.Add(familia.Id, familia.NombreFamilia);
            }
        }

        public async Task cargarSubFamiliaInterfazAsync(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazSubFamilia interfaz = new RepositorioSubFamilia(contexto);

            var subFamilias = await interfaz.ObtenerSubFamiliasPorFamilia(MiValorId.ValorCompartidoCat, filtro);

            dtSubCategoria.Rows.Clear(); // Limpiar las filas de la subcategoría
            dtProducto.Rows.Clear(); // Limpiar las filas del producto

            foreach (var subFam in subFamilias)
            {
                dtSubCategoria.Rows.Add(subFam.Id, subFam.NombreSubFamilia);
            }
        }
        public async Task cargarMercanciaInterfazAsync(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazMercancia interfaz = new RepositorioMercancia(contexto);

            var mercancias = await interfaz.ObtenerMercanciasPorSubcategoria(MiValorId.ValorCompartidoSubCat, filtro);

            dtProducto.Rows.Clear(); // Limpiar las filas del producto

            foreach (var producto in mercancias)
            {
                dtProducto.Rows.Add(producto.Id, producto.Nombre, producto.dMer, producto.Existencias, producto.idUnid, producto.NombreUnidad);
            }

        }
        private async void Producto_Load(object sender, EventArgs e)
        {
            // Le asigno el valor Categoría para poder usarlo en el textbox que me busca las letras o palabras y me las filtra
            nivelActual = "Categoría";// Cuando carga la interfaz el nivel actual es Categoría
            await cargarFamiliaInterfazAsync();// Cargar en la interfaz la familia
        }

        private async void txtfBuscar_TextChanged(object sender, EventArgs e)
        {
            elFiltro(cbFiltrado.Text);
            elFiltro(nivelActual);
        }

        private async void elFiltro(string opcion) 
        {
            string buscar = txtfBuscar.Text.Trim();

            switch (opcion)// Variable que se le asignan los strings Categoría, Subcategoría o Producto
            {
                case "Categoría": // El nivel actual es categoría cuando carga la interfaz
                    dtCategoria.Rows.Clear();// Limpiar las filas de la categoría
                    await cargarFamiliaInterfazAsync(buscar); // Cargar categoría
                    break;
                case "Subcategoría":// El nivel actual es subcategoría cuando clicas en categoría
                    dtSubCategoria.Rows.Clear(); // Limpiar las filas de la subcategoría
                    await cargarSubFamiliaInterfazAsync(buscar); // Cargar subcategoría
                    break;
                case "Producto":// El nivel actual es producto cuando clicas en subcategoría
                    dtProducto.Rows.Clear(); // Limpiar las filas del producto
                    await cargarMercanciaInterfazAsync(buscar);// Cargar producto
                    break;
            }
        }
        private void cbFiltrado_Click(object sender, EventArgs e)
        {
            if (cbFiltrado.Text == "Filtrado")
            {
                cbFiltrado.Items.RemoveAt(0);
            }
        }

        private void dtCategoria_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtCategoria.Columns["Opcion_Categoria"].Index)
            {
                pintarIconosEnCelda(e); // Método que contiene y pinta los iconos añadir, editar y eliminar
            }
        }
        private async void dtCategoria_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Le asigno el valor Subcategoría para poder usarlo en el textbox que me busca las letras o palabras y me las filtra
            nivelActual = "Subcategoría";
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                    idCat = Convert.ToInt32(dtCategoria.Rows[e.RowIndex].Cells["Id_cat"].Value);
                    MiValorId.ValorCompartidoCat = idCat; // Le asigno el id a mi variable estática
                    Debug.WriteLine("El id Seleccionado en Categoría: " + MiValorId.ValorCompartidoCat);


                    await cargarSubFamiliaInterfazAsync();
                    // Guardo en mi variable estática el nombre de la categoría para mostralo en combobox a la hora de añadir
                    DataGridViewRow filaSelec = dtCategoria.Rows[e.RowIndex];
                    var valorCelda = filaSelec.Cells["Categoria"].Value?.ToString();

                    if (!string.IsNullOrEmpty(valorCelda))
                    {
                        MiValorId.ValorCompartidoNomCat = valorCelda;
                        Debug.WriteLine("Nombre categoría: " + valorCelda);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fallo en la categoría", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Debug.WriteLine($"Error: {ex.Message}\n\n{ex.StackTrace}");
                }

            }

            Debug.WriteLine("ENCABEZADO: " + MiValorId.ValorCompartidoCat);

            Debug.WriteLine("El nombre de la categoría seleccionado es: " + MiValorId.ValorCompartidoNomCat);

            if (e.RowIndex >= 0 && e.ColumnIndex == dtCategoria.Columns["Opcion_Categoria"].Index)
            {
                Rectangle celda = dtCategoria.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                int tam_icon = 16;
                int espaciado = 10;
                int anchura_total = (tam_icon * 3) + (espaciado * 2) - espaciado;

                int ix = celda.Left + (celda.Width - anchura_total) / 2;
                int ratonx = dtCategoria.PointToClient(Cursor.Position).X;
                int rx = ratonx - ix;

                // Cojo el índice de mi fila para saber en que fila estoy y después hacer los cambios desde ahí
                DataGridViewRow filaSelec = dtCategoria.Rows[e.RowIndex];

                if (rx >= 0 && rx < tam_icon) // Icono añadir categoría (familia)
                {
                    AnyadirCategoria anyadir = new AnyadirCategoria();
                    //anyadir.Visible = true;
                    if (anyadir.ShowDialog() == DialogResult.OK)
                    {
                        string nuevoNom = anyadir.NuevaCategoria;
                        filaSelec.Cells["Categoria"].Value = nuevoNom;

                        /*
                         * Vuelvo a cargar la lista para evitar el fallo de que no se me cree el id
                         * por si acaso el usuario editase o eliminase al instante de añadir
                         */
                        await cargarFamiliaInterfazAsync();
                    }

                    //dtCategoria.Rows.Clear(); // Cada vez que añada un campo es que si hay muchos datos tardará más en iniciar todo de nuevo
                    //cargarDatos(); //Actualizar los datos de nuevo

                }
                else if (rx >= tam_icon + espaciado && rx < 2 * tam_icon + espaciado) // Icono editar categoría (familia)
                {
                    //DataGridViewRow filaSelec = dtCategoria.Rows[e.RowIndex];

                    if (filaSelec.Cells["Categoria"].Value == null)
                    {
                        MessageBox.Show("No se puede editar ya que no hay datos en la fila de la categoría.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        nomCat = filaSelec.Cells["Categoria"].Value.ToString();

                        EditarCategoria editar = new EditarCategoria();
                        Debug.WriteLine("Id Selec: " + MiValorId.ValorCompartidoCat);
                        editar.editarCategoria(nomCat);
                        //editar.Visible = true;

                        Debug.WriteLine("El id del usuario es: " + MiValorId.ValorCompartidoIdUsuario);
                        if (editar.ShowDialog() == DialogResult.OK)
                        {
                            //Con POCOS registros si que se podría limpiar todo, pero con MUCHOS es más eficiente actualizar solo la UI
                            //dtCategoria.Rows.Clear(); // Esto limpia toda la tabla. Tengo que intentar limpiar la fila actualizada del ID 
                            string nuevoNomCat = editar.NuevoNombreCategoria;// Cojo el nombre del textBox de la otra clase
                            filaSelec.Cells["Categoria"].Value = nuevoNomCat;// Actualizo ese nombre (solo en UI) de esa filaSeleccionada 
                                                                             //cargarDatos(); //Si hay muchos registros esto tardará en cargar por lo que no es eficiente

                            using (var contexto = new AlmacenamientoContexto())
                            {
                                string cambioRealizado = $"Se ha editado la categoría {nomCat} a {nuevoNomCat}";

                                var histMer = new HistorialFam
                                {
                                    IdUsuario = MiValorId.ValorCompartidoIdUsuario, //El usuario que haya ingresado
                                    IdFamilia = MiValorId.ValorCompartidoCat,
                                    FechaHora = fechaHora,
                                    Cambios = cambioRealizado
                                };

                                contexto.HistorialFams.Add(histMer);
                                contexto.SaveChanges();// Da error al guardarlo
                            }
                        }
                    }

                }
                else if (rx >= 2 * (tam_icon + espaciado) && rx < 3 * tam_icon + 2 * espaciado) // Icono eliminar categoría (familia)
                {
                    try
                    {
                        //DataGridViewRow filaSelec = dtCategoria.Rows[e.RowIndex];
                        Debug.WriteLine(filaSelec);
                        if (filaSelec.Cells["Categoria"].Value != null)
                        {
                            // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                            idCat = Convert.ToInt32(filaSelec.Cells["Id_cat"].Value);
                            MiValorId.ValorCompartidoCat = idCat; // Le asigno el id de a mi variable estática
                            string nombre = filaSelec.Cells["Categoria"].Value.ToString();
                            Debug.WriteLine(MiValorId.ValorCompartidoCat);
                            DialogResult confirmar = MessageBox.Show($"¿Estás seguro de que deseas eliminar la categoría {nombre}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                            if (confirmar == DialogResult.Yes)
                            {
                                using (var contexto = new AlmacenamientoContexto())
                                {
                                    string cambioRealizado = $"Se ha eliminado la categoría {MiValorId.ValorCompartidoCat} con nombre {nombre}";

                                    var histFam = new HistorialFam
                                    {
                                        IdUsuario = MiValorId.ValorCompartidoIdUsuario, //El usuario que haya ingresado
                                        IdFamilia = MiValorId.ValorCompartidoCat,
                                        FechaHora = fechaHora,
                                        Cambios = cambioRealizado
                                    };

                                    contexto.HistorialFams.Add(histFam);
                                    contexto.SaveChanges();

                                    var categoria = contexto.TxFamilia.Find(MiValorId.ValorCompartidoCat);
                                    if (categoria != null)
                                    {
                                        //contexto.Tx_Familia.Remove(categoria);
                                        //dtCategoria.Rows.Clear();
                                        //cargarDatos(); 

                                        categoria.SwControlBorrado = true; //Conservar el dato por si hay que utilizarlo

                                        int cambios = contexto.SaveChanges();
                                        if (cambios > 0)
                                        {
                                            MessageBox.Show($"Categoría {nombre} eliminada correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            //dtCategoria.Rows.Clear(); //Limpiar la tabla
                                            //cargarDatos(); //Volver a cargar la tabla. NO ES LO MÁS ÓPTIMO
                                            await cargarFamiliaInterfazAsync(); // Cargar la tabla 
                                        }
                                        else
                                        {
                                            MessageBox.Show("No se han realizado cambios");
                                        }

                                    }
                                    else
                                    {
                                        MessageBox.Show("Producto eliminado correctamente.");
                                    }
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("No se puede eliminar ya que no hay datos en la fila de la categoría.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puede eliminar ya que no hay datos en la fila del producto", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //MessageBox.Show("Error real: " + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dtSubCategoria_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtSubCategoria.Columns["Opcion_SubCategoria"].Index)
            {
                pintarIconosEnCelda(e); // Método que contiene y pinta los iconos añadir, editar y eliminar

            }
        }

        private async void dtSubcategoria_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Le asigno el valor Producto para poder usarlo en el textbox que me busca las letras o palabras y me las filtra
            nivelActual = "Producto";

            Debug.WriteLine("El nombre de la subcategoría es: " + MiValorId.ValorCompartidoNomSubCat);
            if (e.RowIndex >= 0)
            {
                try
                {
                    //El Id dentro del try para que el encabezado no de fallo
                    // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                    idSubCatSeleccionada = Convert.ToInt32(dtSubCategoria.Rows[e.RowIndex].Cells["Id_subcat"].Value);
                    MiValorId.ValorCompartidoSubCat = idSubCatSeleccionada.Value; // Le asigno el id de a mi variable estática
                    Debug.WriteLine("Id-> " + MiValorId.ValorCompartidoSubCat);
                    // Guardo en mi variable estática el nombre de la subcategoría para mostralo en combobox a la hora de añadir
                    DataGridViewRow filaSelec = dtSubCategoria.Rows[e.RowIndex];
                    var valorCelda = filaSelec.Cells["Subcategoria"].Value?.ToString();

                    if (!string.IsNullOrEmpty(valorCelda))
                    {
                        MiValorId.ValorCompartidoNomSubCat = valorCelda;
                    } 

                    await cargarMercanciaInterfazAsync();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fallo en la subcategoría", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Debug.WriteLine($"Error: {ex.Message}\n\n{ex.StackTrace}");
                }

            }

            if (e.RowIndex >= 0 && e.ColumnIndex == dtSubCategoria.Columns["Opcion_SubCategoria"].Index)
            {
                Rectangle celda = dtSubCategoria.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                int tam_icon = 16;
                int espaciado = 10;
                int anchura_total = (tam_icon * 3) + (espaciado * 2) - espaciado;

                int ix = celda.Left + (celda.Width - anchura_total) / 2;
                int ratonx = dtSubCategoria.PointToClient(Cursor.Position).X;
                int rx = ratonx - ix;

                // Cojo el índice de mi fila para saber en que fila estoy y después hacer los cambios desde ahí
                DataGridViewRow filaSelec = dtSubCategoria.Rows[e.RowIndex];

                if (rx >= 0 && rx < tam_icon) // Icono añadir subcategoría (subfamilia)
                {
                    AnyadirSubCategoria anyadir = new AnyadirSubCategoria();

                    if (anyadir.ShowDialog() == DialogResult.OK)
                    {
                        // Recojo el nombre que ha introducido el usuario y lo guardo en la nueva cadena
                        string nuevaSubcat = anyadir.NuevaSubCategoria;
                        // La fila seleccionada tiene un id al cual le paso el nombre de la subcategoría mediante
                        filaSelec.Cells["Subcategoria"].Value = nuevaSubcat;

                        /*
                         * Vuelvo a cargar la lista para evitar el fallo de que no se me cree el id
                         * por si acaso el usuario editase o eliminase al instante de añadir
                         */

                        await cargarSubFamiliaInterfazAsync();
                    }

                }
                else if (rx >= tam_icon + espaciado && rx < 2 * tam_icon + espaciado) // Icono editar subcategoría (subfamilia)
                {
                    try
                    {
                        if (filaSelec.Cells["Subcategoria"].Value == null)
                        {
                            MessageBox.Show("No se puede editar ya que no hay datos en la fila de la subcategoría.\nClicka en Categoría para a ver si hay algún campo seleccionado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            string nomSubCat = filaSelec.Cells["Subcategoria"].Value.ToString();
                            // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                            idSubCatSeleccionada = Convert.ToInt32(filaSelec.Cells["Id_subcat"].Value);
                            MiValorId.ValorCompartidoSubCat = idSubCatSeleccionada.Value; // Le asigno el id de a mi variable estática

                            EditarSubCategoria editar = new EditarSubCategoria();
                            Debug.WriteLine("El Id es: " + idSubCatSeleccionada);
                            editar.editarSubCategoria(nomSubCat);

                            if (editar.ShowDialog() == DialogResult.OK)
                            {
                                string nuevoNomSubCat = editar.NuevoNombreSubCategoria;
                                filaSelec.Cells["Subcategoria"].Value = nuevoNomSubCat;

                                using (var contexto = new AlmacenamientoContexto())
                                {
                                    string cambioRealizado = $"Se ha editado la subcategoría {nomSubCat} a {nuevoNomSubCat}";

                                    var hist = new HistorialSubfam
                                    {
                                        IdUsuario = MiValorId.ValorCompartidoIdUsuario, // El usuario que haya ingresado
                                        IdSubfamilia = MiValorId.ValorCompartidoSubCat, // El valor estático guardado
                                        FechaHora = fechaHora,
                                        Cambios = cambioRealizado
                                    };

                                    contexto.HistorialSubfams.Add(hist);
                                    contexto.SaveChanges();
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puede editar ya que no hay datos en la fila de la subcategoría", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }
                else if (rx >= 2 * (tam_icon + espaciado) && rx < 3 * tam_icon + 2 * espaciado) // Icono eliminar subcategoría (subfamilia)
                {
                    try
                    {
                        Debug.WriteLine(filaSelec);

                        if (filaSelec.Cells["Subcategoria"].Value != null)
                        {
                            if (filaSelec.Cells["Opcion_SubCategoria"].Selected)
                            {
                                // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                                int idSubCategoria = Convert.ToInt32(filaSelec.Cells["Id_subcat"].Value);
                                string nombre = filaSelec.Cells["Subcategoria"].Value.ToString();
                                Debug.WriteLine(idSubCategoria);

                                DialogResult confirmar = MessageBox.Show($"¿Estás seguro de que deseas eliminar la subcategoría {nombre}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                                if (confirmar == DialogResult.Yes)
                                {
                                    using (var contexto = new AlmacenamientoContexto())
                                    {
                                        string cambioRealizado = $"Se ha eliminado la subcategoría {idSubCategoria} con nombre {nombre}";

                                        var histSubFam = new HistorialSubfam
                                        {
                                            IdUsuario = MiValorId.ValorCompartidoIdUsuario, // El usuario que haya ingresado
                                            IdSubfamilia = idSubCategoria,
                                            FechaHora = fechaHora,
                                            Cambios = cambioRealizado
                                        };

                                        contexto.HistorialSubfams.Add(histSubFam);
                                        contexto.SaveChanges();

                                        var categoria = contexto.TxSubfamilia.Find(idSubCategoria);
                                        if (categoria != null)
                                        {
                                            // Cuando el dato este en true no lo muestro en la ui                                          
                                            categoria.SwControlBorrado = true; // Conservar el dato por si hay que utilizarlo

                                            int cambios = contexto.SaveChanges();
                                            if (cambios > 0)
                                            {
                                                MessageBox.Show($"Subcategoría {nombre} eliminada correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                                await cargarSubFamiliaInterfazAsync(); // Cargar la tabla subfamilia
                                            }
                                            else
                                            {
                                                MessageBox.Show("No se han realizado cambios");
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Producto eliminado correctamente.");
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("No se puede eliminar ya que no hay datos en la fila de la subcategoría.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puede eliminar ya que no hay datos en la fila de la subcategoría", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Debug.WriteLine("Error en la línea: " + ex.StackTrace + " y mi mensaje: " + ex.Message);
                    }
                }
            }
        }

        private void dtProducto_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtProducto.Columns["Opcion_Producto"].Index)
            {
                pintarIconosEnCelda(e); // Método que contiene y pinta los iconos añadir, editar y eliminar
            }
        }

        private async void dtProducto_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtProducto.Columns["Opcion_Producto"].Index)
            {
                // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                idProd = Convert.ToInt32(dtProducto.Rows[e.RowIndex].Cells["Id_prod"].Value);
                MiValorId.ValorCompartidoProd = idProd; // Le asigno el id de a mi variable estática
                Debug.WriteLine("Valor unidad: " + MiValorId.ValorCompartidoProd);
                // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                idUnid = Convert.ToInt32(dtProducto.Rows[e.RowIndex].Cells["Id_unidad"].Value);
                MiValorId.ValorCompartidoUnid = idUnid; // Le asigno el id de a mi variable estática
                Debug.WriteLine("Valor unidad: " + MiValorId.ValorCompartidoUnid);

                Rectangle celda = dtProducto.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                int tam_icon = 16;
                int espaciado = 10;
                int anchura_total = (tam_icon * 3) + (espaciado * 2) - espaciado;

                int ix = celda.Left + (celda.Width - anchura_total) / 2;
                int ratonx = dtProducto.PointToClient(Cursor.Position).X;
                int rx = ratonx - ix;

                // Cojo el índice de mi fila para saber en que fila estoy y después hacer los cambios desde ahí
                DataGridViewRow filaSelec = dtProducto.Rows[e.RowIndex];

                if (rx >= 0 && rx < tam_icon) // Icono añadir
                {
                    AnyadirDatos anyadir = new AnyadirDatos();

                    if (anyadir.ShowDialog() == DialogResult.OK)
                    {
                        string nuevoNomCat = anyadir.NuevoNombreProducto;
                        filaSelec.Cells["Nom"].Value = nuevoNomCat;
                        string nuevaDes = anyadir.NuevaDescripcion;
                        filaSelec.Cells["Descripcion"].Value = nuevaDes;
                        string nuevaCantExist = anyadir.NuevaCantExistencia;
                        filaSelec.Cells["existencias"].Value = nuevaCantExist;
                        string nuevoTipUni = anyadir.NuevaUnidad;
                        filaSelec.Cells["Tipos_Unidades"].Value = nuevoTipUni;
                        Debug.WriteLine("Unidad " + nuevoTipUni);

                        /*
                         * Vuelvo a cargar la lista para evitar el fallo de que no se me cree el id
                         * por si acaso el usuario editase o eliminase al instante de añadir
                         */

                        await cargarMercanciaInterfazAsync();

                        string cambioRealizado = $"Se añadió: \nProducto: {nuevoNomCat}\nDescripción:{nuevaDes}\nExistencias:{nuevaCantExist}\nTipo de unidad:{nuevoTipUni}";

                        using (var contexto = new AlmacenamientoContexto())
                        {
                            var histMer = new HistorialMer
                            {
                                IdUsuario = MiValorId.ValorCompartidoIdUsuario, // El usuario que haya ingresado
                                IdMercancia = MiValorId.ValorCompartidoProd, 
                                FechaHora = fechaHora,
                                Cambios = cambioRealizado
                            };

                            contexto.HistorialMers.Add(histMer);
                            contexto.SaveChanges();
                        }

                    }

                }
                else if (rx >= tam_icon + espaciado && rx < 2 * tam_icon + espaciado) // Icono editar producto (mercancia)
                {

                    try
                    {
                        if (filaSelec.Cells["Nom"].Value == null)
                        {
                            MessageBox.Show("No se puede editar ya que no hay datos en la fila del producto.\nClicka en Subcategoría para a ver si hay algún campo seleccionado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            nombre = filaSelec.Cells["Nom"].Value.ToString();
                            des = filaSelec.Cells["Descripcion"].Value.ToString();
                            controlStock = filaSelec.Cells["existencias"].Value.ToString();
                            tipUni = filaSelec.Cells["Tipos_Unidades"].Value.ToString();
                            Debug.WriteLine("Los datos: " + nombre + " " + des + " " + controlStock + " " + idUnid);

                            EditarDatos editarDatos = new EditarDatos();
                            editarDatos.editarProducto(nombre, des, controlStock, tipUni);

                            if (editarDatos.ShowDialog() == DialogResult.OK)
                            {
                                // Paso todos los nuevos valores a la fila
                                string nuevoNomCat = editarDatos.NuevoNombreProducto;
                                filaSelec.Cells["Nom"].Value = nuevoNomCat;
                                string nuevaDes = editarDatos.NuevaDescripcion;
                                filaSelec.Cells["Descripcion"].Value = nuevaDes;
                                string nuevaCantExist = editarDatos.NuevaCantExistencia;
                                filaSelec.Cells["existencias"].Value = nuevaCantExist;
                                string nuevoTipUni = editarDatos.NuevaUnidad;
                                filaSelec.Cells["Tipos_Unidades"].Value = nuevoTipUni;
                                Debug.WriteLine("Unidad " + nuevoTipUni);

                                //Igual pongo el color de nuevoNomCat en verde
                                //RichTextBox richTextBox = new RichTextBox();
                                //richTextBox.SelectionColor = Color.Green;
                                //richTextBox.AppendText(nuevoNomCat);


                                using (var contexto = new AlmacenamientoContexto())
                                {
                                    string? cambioRealizado = null;

                                    if (nombre != nuevoNomCat || des != nuevaDes || controlStock != nuevaCantExist || tipUni != nuevoTipUni)
                                    {
                                        List<(string texto, string valorAntiguo, string valorNuevo)> cambios = new List<(string, string, string)>();

                                        if (nombre != nuevoNomCat)
                                        {
                                            cambios.Add(("el nombre del producto", nombre, nuevoNomCat));
                                        }
                                        if (des != nuevaDes)
                                        {
                                            cambios.Add(("la nueva descripcion", des, nuevaDes));
                                        }
                                        if (controlStock != nuevaCantExist)
                                        {
                                            cambios.Add(("la cantidad de stock", controlStock, nuevaCantExist));
                                        }
                                        if (tipUni != nuevoTipUni)
                                        {
                                            cambios.Add(("el tipo de unidad", tipUni, nuevoTipUni));
                                        }

                                        if (cambios.Count > 0)
                                        {
                                            cambioRealizado = "Se ha editado " + string.Join(", ", cambios.Select(c => $"{c.texto} de {c.valorAntiguo} a {c.valorNuevo}"));

                                            var hist = new HistorialMer
                                            {
                                                IdUsuario = MiValorId.ValorCompartidoIdUsuario, //El usuario que haya ingresado
                                                IdMercancia = MiValorId.ValorCompartidoProd, // El valor estático guardado
                                                FechaHora = fechaHora,
                                                Cambios = cambioRealizado
                                            };

                                            contexto.HistorialMers.Add(hist);
                                            contexto.SaveChanges();
                                        }
                                    }

                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Fallo en línea: " + ex.StackTrace + " y men " + ex.Message);
                        MessageBox.Show("No se puede editar ya que no hay datos en la fila del producto", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                else if (rx >= 2 * (tam_icon + espaciado) && rx < 3 * tam_icon + 2 * espaciado) // Icono eliminar producto (mercancia)
                {
                    try
                    {
                        Debug.WriteLine(filaSelec);
                        int idProducto = Convert.ToInt32(filaSelec.Cells["Id_prod"].Value);
                        if (filaSelec.Cells["Nom"].Value != null)
                        {
                            if (filaSelec.Cells["Opcion_Producto"].Selected)
                            {
                                string nombre = filaSelec.Cells["Nom"].Value.ToString();
                                Debug.WriteLine(idProducto);
                                DialogResult confirmar = MessageBox.Show($"¿Estás seguro de que deseas eliminar el producto {nombre}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                                if (confirmar == DialogResult.Yes)
                                {
                                    using (var contexto = new AlmacenamientoContexto())
                                    {
                                        string cambioRealizado = $"Se ha eliminado el producto {idProducto} con nombre {nombre}";

                                        var histProd = new HistorialMer
                                        {
                                            IdUsuario = MiValorId.ValorCompartidoIdUsuario, //El usuario que haya ingresado
                                            IdMercancia = idProducto,
                                            FechaHora = fechaHora,
                                            Cambios = cambioRealizado
                                        };

                                        contexto.HistorialMers.Add(histProd);
                                        contexto.SaveChanges();
                                        var producto = contexto.Mercancia.Find(idProducto);
                                        if (producto != null)
                                        {
                                            //contexto.Mercancia.Remove(producto);
                                            // Cuando el dato este en true no lo muestro en la ui
                                            producto.SwControlBorrado = true; //Conservar el dato por si hay que utilizarlo

                                            int cambios = contexto.SaveChanges();
                                            if (cambios > 0)
                                            {
                                                MessageBox.Show($"Producto {nombre} eliminado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                                //dtProducto.Rows.Clear(); //Limpiar la tabla 
                                                await cargarMercanciaInterfazAsync(); //Cargar la tabla 
                                            }
                                            else
                                            {
                                                MessageBox.Show("No se han realizado cambios");
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Producto eliminado correctamente.");
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("No se puede eliminar ya que no hay datos en la fila del producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puede eliminar ya que no hay datos en la fila del producto", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //MessageBox.Show("Error real: " + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
        }

        /*
         * Método que contiene y pinta los iconos añadir, editar y eliminar
         */
        public void pintarIconosEnCelda(DataGridViewCellPaintingEventArgs e)
        {
            e.Paint(e.CellBounds, DataGridViewPaintParts.All);

            int tam_icon = 16;
            int espaciado = 10;
            int anchura_total = (tam_icon * 3) + (espaciado * 2);

            int x = e.CellBounds.Left + (e.CellBounds.Width - anchura_total) / 2;
            int y = e.CellBounds.Top + (e.CellBounds.Height - tam_icon) / 2;

            //Utilizo mi carpeta Properties y accedo a la clase Resources para acceder a los recursos
            e.Graphics.DrawImage(Properties.Resources.agregar, new Rectangle(x, y, tam_icon, tam_icon));
            e.Graphics.DrawImage(Properties.Resources.editar, new Rectangle(x + tam_icon + espaciado, y, tam_icon, tam_icon));
            e.Graphics.DrawImage(Properties.Resources.eliminar, new Rectangle(x + 2 * (tam_icon + espaciado), y, tam_icon, tam_icon));

            e.Handled = true; // Detengo el proceso
        }

        //Esto es para que salga un recuadro pequeño indicando la acción cuando pasas el ratón por encima (Añadir,Edtiar,Eliminar)
        /*private void dtProducto_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtProducto.Columns["Opcion_Producto"].Index)
            {
                int tam_icon = 16;
                int espaciado = 10;
                int anchura_total = (tam_icon * 3) + (espaciado * 2);

                Rectangle celda = dtProducto.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);

                int iconos = (celda.Width - anchura_total) / 2;
                //int y = celda.Top + (celda.Height - tam_icon) / 2;

                int rx = dtProducto.PointToClient(Cursor.Position).X - celda.Left;
                int pos = rx - iconos;
                //int rx = ratonx - x;

                string texto = "";

                if (pos >= 0 && pos < tam_icon)
                {
                    texto = "Añadir";
                }
                else if (pos >= tam_icon + espaciado && pos < (tam_icon * 2 - espaciado))
                {
                    texto = "Editar";
                }
                else if (pos >= (tam_icon * 2 + espaciado * 2) && pos < (tam_icon * 3 - espaciado * 2))
                {
                    texto = "Eliminar";
                }

                

                if (texto != textoActual)
                {
                    textoActual = texto;
                    toolTip.Hide(dtProducto);
                    if (!string.IsNullOrEmpty(texto))
                    {
                        Point raton = dtProducto.PointToClient(Cursor.Position);
                        toolTip.Show(texto, dtProducto, raton.X + 10, raton.Y + 10, 3000);
                    }
                }
               
            }
            else 
            { 
                toolTip.Hide(dtProducto);
                textoActual = "";
                //ultimaX = -1;
                //ultimaY = -1;
            }
        }*/

        //void anyadirDatos(string nom, string des, string existencia, string unid)
        //{

        //}


        //Antigüos métodos que utilizaba antes. Ahora uso async Task
        /*void cargarDatosSubCategoria(int idSeleccionado)
        {
            using (var contexto = new AlmacenamientoContexto())
            {
                var res_subcat = (from subfam in contexto.Tx_Subfamilia
                                  join cat in contexto.Mercancia
                                  on subfam.Id equals cat.IdTipoMercancia
                                  join unid in contexto.Tx_TiposUnidades
                                  on cat.IdUnidad equals unid.Id
                                  join detmer in contexto.DetalleMercancia
                                  on cat.Id equals detmer.IdDetalleMercancia
                                  where subfam.Id == idSeleccionado
                                  select new
                                  {
                                      iSubCat = subfam.Id,
                                      cNombre = subfam.NombreSubFamilia,
      
                                  }).ToList();

                dtSubCategoria.Columns["Id_subcat"].Visible = false;
                dtProducto.Columns["Id_prod"].Visible = false;
                dtSubCategoria.Rows.Clear();


                foreach (var campSubCat in res_subcat)
                {
                    dtSubCategoria.Rows.Add(campSubCat.iSubCat, campSubCat.cNombre);
                }

            }

        }*/
        /*
        public void cargarDatosProducto(int idSeleccionado)
        {
            using (var contexto = new AlmacenamientoContexto())
            {
                var res_subcat = (from subfam in contexto.Tx_Subfamilia
                                  join cat in contexto.Mercancia
                                  on subfam.Id equals cat.IdTipoMercancia
                                  join unid in contexto.Tx_TiposUnidades
                                  on cat.IdUnidad equals unid.Id
                                  join detmer in contexto.DetalleMercancia
                                  on cat.Id equals detmer.IdDetalleMercancia
                                  where subfam.Id == idSeleccionado && 
                                  cat.Sw_ControlBorrado == false
                                  select new
                                  {
                                      iCat = cat.Id,
                                      cNombre = cat.Nombre,
                                      dMer = detmer.Nombre,
                                      cControlStock = cat.Existencias,
                                      idUnid = unid.Id,
                                      cTipUnd = unid.NombreUnidad
                                  }).ToList();

                dtSubCategoria.Columns["Id_subcat"].Visible = false;
                dtProducto.Columns["Id_prod"].Visible = false;
                //dtProducto.Columns["Id_unidad"].Visible = false;
                dtProducto.Rows.Clear();


                foreach (var campMer in res_subcat)
                {
                    dtProducto.Rows.Add(campMer.iCat, campMer.cNombre, campMer.dMer, campMer.cControlStock, campMer.idUnid,campMer.cTipUnd);
                }

            }

        }

        //void()
        public void actualizarDatos(string nom, string d, string exist, string unidad)
        {
            nombre = nom;
            des = d;
            controlStock = exist;
            tipUni = unidad;
        }


        private void cargarDatosCategoria(int idSeleccionado)
        {
            using (var contexto = new AlmacenamientoContexto())
            {
                var res_subcat = (from subfam in contexto.Tx_Subfamilia
                                  join cat in contexto.Mercancia
                                  on subfam.Id equals cat.IdTipoMercancia
                                  join unid in contexto.Tx_TiposUnidades
                                  on cat.IdUnidad equals unid.Id
                                  join detmer in contexto.DetalleMercancia
                                  on cat.Id equals detmer.IdDetalleMercancia
                                  where subfam.Id == idSeleccionado &&
                                  subfam.Sw_ControlBorrado == false
                                  select new
                                  {
                                      iCat = cat.Id,
                                      cNombre = cat.Nombre,
                                      dMer = detmer.Nombre,
                                      cControlStock = cat.Existencias,
                                      cTipUnd = unid.NombreUnidad
                                  }).ToList();

                dtSubCategoria.Columns["Id_subcat"].Visible = false;
                dtProducto.Columns["Id_prod"].Visible = false;
                dtProducto.Rows.Clear();


                foreach (var campMer in res_subcat)
                {
                    dtProducto.Rows.Add(campMer.iCat, campMer.cNombre, campMer.dMer, campMer.cControlStock, campMer.cTipUnd);
                }

            }
        }

      

        //Cambiar el método para ponerlo como el de arriba para poder usar el campo control de borrado (Sw_ControlBorrado)
        public void cargarDatos()
        {

            try
            {
                using (var contexto = new AlmacenamientoContexto())
                {
                    //var listaFamilia = contexto.Tx_Familia.ToList();

                    var resFam = (from fam in contexto.Tx_Familia
                                  where fam.Sw_ControlBorrado == false
                                  select new
                                  {
                                    idFam = fam.Id,
                                    nFam = fam.NombreFamilia
                                  }).ToList();
                    //var listaSubFamilia = contexto.Tx_Subfamilia.ToList();
                    //var listaMercancia = contexto.Mercancia.ToList();
                    //var listaUnidad = contexto.Tx_TiposUnidades.ToList();
              
                      //Ocultar el campo id al usuario.
                      //Es necesario tenerlo en la tabla para las conexiones, pero oculto.
                 
                    dtCategoria.Columns["Id_cat"].Visible = false;
                    dtSubCategoria.Columns["Id_subcat"].Visible = false;
                    dtProducto.Columns["Id_prod"].Visible = false;
                    //dtCategoria.Columns["Id_subcat"].Visible = false;
                    //if (listaFamilia.Count == 0)
                    //{
                    //    Debug.WriteLine("No se encontraron registros en la tabla Familias.");
                    //    return;
                    //}
                    //dtCategoria.AutoGenerateColumns = true;
                    //dtCategoria.DataSource = listaFamilia;

                    foreach (var d in resFam)
                    {
                        dtCategoria.Rows.Add(d.idFam,d.nFam);
                        //Debug.WriteLine(nomFam.NombreFamilia);


                    }

                    //foreach (var nomSubFam in listaSubFamilia)
                    //{

                    //    //var idFam = contexto.Tx_Familia.Where(i => i.Id == nomFam.Id).ToList();
                    //    dtSubcategoria.Rows.Add(nomSubFam.NombreSubFamilia);

                    //}

                    //foreach (var campMer in listaMercancia)
                    //{
                    //    foreach (var nomUnid in listaUnidad)
                    //    {
                    //        dtProducto.Rows.Add(campMer.Nombre, campMer.Existencias, nomUnid.NombreUnidad);
                    //    }

                    //}

                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}\n\n{ex.StackTrace}");
            }
        }*/


    }
}

