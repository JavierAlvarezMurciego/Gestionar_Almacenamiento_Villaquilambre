using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Formularios;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Diagnostics;


namespace Gestionar_Almacen_Mejorado
{
    public partial class Movimiento : Form
    {
        private Producto producto;
        private string? nombre, cant, origen, destino, fecha;
        private int? idDetMer, idMovimiento, idOrig, idDest;
        private DateTime fechaHora;
        private readonly InterfazOrigenDestino repositorio;

        public Movimiento()
        {
            InitializeComponent();
            producto = new Producto(); // Creo un nuevo objeto Producto solo para llamar al método pintarIconosEnCelda()
            fechaHora = DateTime.Now;
            txtfBuscar.PlaceholderText = "Buscar movimiento"; // Texto orientativo que aparece en el textbox y se quita cuando vas a meter datos
            var opciones = new DbContextOptionsBuilder<AlmacenamientoContexto>()
                .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog = inventario_obra;Integrated Security=True;")
                .Options;

            var contexto = new AlmacenamientoContexto(opciones);
            repositorio = new RepositorioOrigenDestino(contexto);
        }

        public async Task cargarMovimientoInterfazAsync(string filtro = "")
        {
            var factory = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = factory.CreateDbContext(Array.Empty<string>());

            InterfazDetMovimiento interfaz = new RepositorioDetMovimiento(contexto);

            var mov = await interfaz.ObtenerMovimiento(filtro);


            dtMovimiento.Rows.Clear(); // Limpiar las busquedas anteriores

            foreach (var m in mov)
            {
                dtMovimiento.Rows.Add(m.Id, m.IdDetalleMercancia, m.IdOrigen, m.IdDestino, m.NombreProducto, m.Cantidad, m.NombreOrg, m.NombreDest, m.Fecha);
            }
            dtMovimiento.Sort(dtMovimiento.Columns["fechaActual"], System.ComponentModel.ListSortDirection.Descending);
        }
        // El mismo método que cargarMovimientoInterfazAsync con distintos parametros de entrada
        public async Task cargarFiltradoMovimiento(DateTime desde, DateTime hasta)
        {
            var factory = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = factory.CreateDbContext(Array.Empty<string>());

            InterfazDetMovimiento interfaz = new RepositorioDetMovimiento(contexto);

            var mov = await interfaz.ObtenerMovimiento("", desde, hasta);


            dtMovimiento.Rows.Clear(); // Limpiar las busquedas anteriores

            foreach (var m in mov)
            {
                dtMovimiento.Rows.Add(m.Id, m.IdDetalleMercancia, m.IdOrigen, m.IdDestino, m.NombreProducto, m.Cantidad, m.NombreOrg, m.NombreDest, m.Fecha);
            }
            dtMovimiento.Sort(dtMovimiento.Columns["fechaActual"], System.ComponentModel.ListSortDirection.Descending);
        }


        private async void Movimiento_Load(object sender, EventArgs e)
        {
            cbFiltrado.SelectedIndex = 0;
            await cargarMovimientoInterfazAsync();
            //Arreglar el orden del historial
            //dtMovimiento.Sort(dtMovimiento.Columns["Id_mov"], System.ComponentModel.ListSortDirection.Ascending);
        }

        private void dtMovimiento_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtMovimiento.Columns["opcion_Movimiento"].Index)
            {
                producto.pintarIconosEnCelda(e); // Método que contiene y pinta los iconos añadir, editar y eliminar
            }
        }

        private async void dtMovimiento_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Le asigno los nombres a mis tres variables estáticas
            MiValorId.ValorCompartidoNomProd = dtMovimiento.Rows[e.RowIndex].Cells["categoria"].Value.ToString();
            MiValorId.ValorCompartidoNomOrig = dtMovimiento.Rows[e.RowIndex].Cells["mov_Origen"].Value.ToString();
            MiValorId.ValorCompartidoNomDest = dtMovimiento.Rows[e.RowIndex].Cells["mov_Destino"].Value.ToString();

            if (e.RowIndex >= 0 && e.ColumnIndex == dtMovimiento.Columns["opcion_Movimiento"].Index)
            {
                // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                idDetMer = Convert.ToInt32(dtMovimiento.Rows[e.RowIndex].Cells["Id_detmer"].Value);
                MiValorId.ValorCompartidoDetMer = idDetMer.Value; // Le asigno el id de a mi variable estática

                // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                idMovimiento = Convert.ToInt32(dtMovimiento.Rows[e.RowIndex].Cells["Id_mov"].Value);
                MiValorId.ValorCompartidoDetMov = idMovimiento.Value; // Le asigno el id de a mi variable estática

                idOrig = Convert.ToInt32(dtMovimiento.Rows[e.RowIndex].Cells["Id_org"].Value);   // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                idDest = Convert.ToInt32(dtMovimiento.Rows[e.RowIndex].Cells["Id_dest"].Value);   // Cojo el id a través del valor que obtengo del índice de la fila seleccionada


                MiValorId.ValorCompartidoOrig = idOrig.Value; // Le asigno el id a mi variable estática
                MiValorId.ValorCompartidoDest = idDest.Value; // Le asigno el id a mi variable estática
                Debug.WriteLine("Id Movimiento seleccionado: " + MiValorId.ValorCompartidoDetMov);

                Rectangle celda = dtMovimiento.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                int tam_icon = 16;
                int espaciado = 10;
                int anchura_total = (tam_icon * 3) + (espaciado * 2) - espaciado;

                int ix = celda.Left + (celda.Width - anchura_total) / 2;
                int ratonx = dtMovimiento.PointToClient(Cursor.Position).X;
                int rx = ratonx - ix;

                // Cojo el índice de mi fila para saber en que fila estoy y después hacer los cambios desde ahí
                DataGridViewRow filaSelec = dtMovimiento.Rows[e.RowIndex];

                if (rx >= 0 && rx < tam_icon) // Icono añadir movimiento
                {
                    AnyadirMovimiento anyadir = new AnyadirMovimiento();
                    if (anyadir.ShowDialog() == DialogResult.OK)
                    {
                        string nuevoNom = anyadir.NuevoNombreProducto;
                        filaSelec.Cells["categoria"].Value = nuevoNom;
                        string nuevaCant = anyadir.NuevaCantExistencia;
                        filaSelec.Cells["Cantidad"].Value = nuevaCant;
                        string nuevOrg = anyadir.NuevoOrigen;
                        filaSelec.Cells["mov_Origen"].Value = nuevOrg;
                        string nuevDes = anyadir.NuevoDestino;
                        filaSelec.Cells["mov_Destino"].Value = nuevDes;
                        DateOnly nuevFech = anyadir.NuevaFechaActual;
                        filaSelec.Cells["fechaActual"].Value = nuevFech;
                    }
                }
                else if (rx >= tam_icon + espaciado && rx < 2 * tam_icon + espaciado) // Icono editar movimiento
                {
                    //try
                    //{
                    if (filaSelec.Cells["categoria"].Value == null)
                    {
                        MessageBox.Show("No se puede editar ya que no hay datos en la fila del movimiento", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        nombre = filaSelec.Cells["categoria"].Value.ToString();
                        cant = filaSelec.Cells["Cantidad"].Value.ToString();
                        origen = filaSelec.Cells["mov_Origen"].Value.ToString();
                        destino = filaSelec.Cells["mov_Destino"].Value.ToString();
                        fecha = filaSelec.Cells["fechaActual"].Value.ToString();

                        //Debug.WriteLine("Los datos: " + nombre+ " "+ cant + " "+orgDes);
                        //Debug.WriteLine("Mi nombre: " + dtMovimiento.Rows[1].Cells["categoria"].ToString());

                        EditarMovimiento edit = new EditarMovimiento();
                        edit.cargarDatMov(nombre, cant, origen, destino, fecha);

                        if (edit.ShowDialog() == DialogResult.OK)
                        {
                            // Paso todos los nuevos valores a la fila
                            string nuevoNom = edit.NuevoNombre;
                            filaSelec.Cells["categoria"].Value = nuevoNom;
                            string nuevaCant = edit.NuevaCantidad;
                            filaSelec.Cells["Cantidad"].Value = nuevaCant;
                            string nuevOrg = edit.NuevOrigen;
                            filaSelec.Cells["mov_Origen"].Value = nuevOrg;
                            string nuevDes = edit.NuevDestino;
                            filaSelec.Cells["mov_Destino"].Value = nuevDes;

                            using (var contexto = new AlmacenamientoContexto())
                            {
                                //RichTextBox richTextBoxHistorial = new RichTextBox(); // Darle color a los cambios del historial

                                string? cambioRealizado = null;

                                if (nombre != nuevoNom || origen != nuevOrg || destino != nuevDes || cant != nuevaCant)
                                {
                                    List<(string texto, string valorAntiguo, string valorNuevo)> cambios = new List<(string, string, string)>();

                                    if (nombre != nuevoNom) // El nombre del producto que había es distinto que el nombre nuevo
                                    {
                                        //cambioRealizado = $"Se ha editato el nombre del producto de {nombre} a {nuevoNom} ";
                                        //cambios.Add($"el nombre del producto de {nombre} a {nuevoNom}");
                                        cambios.Add(("el nombre del producto", nombre, nuevoNom));
                                    }
                                    if (origen != nuevOrg) // El nombre del origen y destino que había es distinto que el nombre nuevo del origen y destino
                                    {
                                        //cambioRealizado = $"Se ha editato el nombre del origen y destino de {orgDes} a {nuevOrgDes} ";
                                        //cambios.Add($"el nombre del origen y destino de {orgDes} a {nuevOrgDes} ");
                                        cambios.Add(("el nombre del origen y destino", origen, nuevOrg));
                                    }
                                    if (origen != nuevDes) // El nombre del origen y destino que había es distinto que el nombre nuevo del origen y destino
                                    {
                                        cambios.Add(("el nombre del destino", destino, nuevDes));
                                    }
                                    if (cant != nuevaCant) // La cantidad que había es distinta a la nueva cantidad que hay
                                    {
                                        //cambioRealizado = $"Se ha editato la cantidad de {cant} a {nuevaCant} ";
                                        //cambios.Add($"la cantidad de {cant} a {nuevaCant}");
                                        cambios.Add(("la cantidad", cant, nuevaCant));
                                    }

                                    if (cambios.Count > 0)
                                    {
                                        cambioRealizado = "Se ha editato " + string.Join(", ", cambios.Select(c => $"{c.texto} de {c.valorAntiguo} a {c.valorNuevo}"));

                                        var histMov = new HistorialMov
                                        {
                                            IdUsuario = MiValorId.ValorCompartidoIdUsuario, // El usuario que haya ingresado
                                            IdMovimiento = MiValorId.ValorCompartidoDetMov,
                                            FechaHora = fechaHora,
                                            Cambios = cambioRealizado
                                        };

                                        contexto.HistorialMovs.Add(histMov);
                                        contexto.SaveChanges();
                                    }

                                    //foreach (var c in cambios) 
                                    //{
                                    //    richTextBoxHistorial.SelectionColor = Color.Black;
                                    //    richTextBoxHistorial.AppendText($"Se ha editato {c.texto} de");

                                    //    richTextBoxHistorial.SelectionColor = Color.IndianRed;
                                    //    richTextBoxHistorial.AppendText(c.valorAntiguo);

                                    //    richTextBoxHistorial.SelectionColor = Color.Black;
                                    //    richTextBoxHistorial.AppendText($"Se ha editato {c.texto} de");

                                    //    richTextBoxHistorial.SelectionColor = Color.PaleGreen;
                                    //    richTextBoxHistorial.AppendText(c.valorNuevo);

                                    //}

                                    //await contexto.SaveChangesAsync();
                                    //var historial = await ObtenerHistorial();
                                }

                            }
                        }
                    }

                }
                else if (rx >= 2 * (tam_icon + espaciado) && rx < 3 * tam_icon + 2 * espaciado) // Icono eliminar movimiento
                {

                    try
                    {
                        Debug.WriteLine("La fila seleccionada es: " + filaSelec);
                        // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                        idMovimiento = Convert.ToInt32(filaSelec.Cells["Id_mov"].Value);
                        MiValorId.ValorCompartidoDetMov = idMovimiento.Value;
                        Debug.WriteLine("El id movimiento: " + MiValorId.ValorCompartidoDetMov);

                        if (filaSelec.Cells["categoria"].Value == null)
                        {
                            MessageBox.Show("No se puede eliminar ya que no hay datos en la fila de los movimimientos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            nombre = filaSelec.Cells["categoria"].Value.ToString();
                            cant = filaSelec.Cells["Cantidad"].Value.ToString();
                            origen = filaSelec.Cells["mov_Origen"].Value.ToString();
                            destino = filaSelec.Cells["mov_Destino"].Value.ToString();

                            string fecha = filaSelec.Cells["fechaActual"].Value.ToString();
                            DialogResult confirmar = MessageBox.Show($"¿Estás seguro de que deseas eliminar el movimiento de {nombre}\n" +
                                $" con la cantidad {cant}, con origen {origen} y su destino {destino} a fecha de {fecha}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                            if (confirmar == DialogResult.Yes)
                            {
                                using (var contexto = new AlmacenamientoContexto())
                                {
                                    string cambioRealizado = $"Se ha eliminado el movimiento con nombre {nombre}, cuya cantidad era {cant}, cuyo origen y destino era {origen}";

                                    var histMov = new HistorialMov
                                    {
                                        IdUsuario = MiValorId.ValorCompartidoIdUsuario, //El usuario que haya ingresado
                                        IdMovimiento = MiValorId.ValorCompartidoDetMov,
                                        FechaHora = fechaHora,
                                        Cambios = cambioRealizado
                                    };

                                    contexto.HistorialMovs.Add(histMov);
                                    contexto.SaveChanges();

                                    var movimiento = contexto.DetMovimientos.Find(MiValorId.ValorCompartidoDetMov);
                                    //Debug.WriteLine("El movimiento: " + movimiento);
                                    if (movimiento != null)
                                    {
                                        movimiento.SwControlBorrado = true;
                                        //Debug.WriteLine("Lo datos son: " + contexto.Det_Movimientos.Remove(movimiento).ToString());
                                        int cambios = contexto.SaveChanges();

                                        if (cambios > 0)
                                        {
                                            //MessageBox.Show("Producto eliminado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                            dtMovimiento.Rows.Clear();

                                            await cargarMovimientoInterfazAsync(); // Vuelvo a cargar los datos en la tabla
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puede eliminar ya que no hay datos en la fila de los movimientos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Debug.WriteLine("El error es: " + ex.Message + "y lo otro: " + ex.StackTrace);
                    }
                }
            }
        }

        private async void txtfBuscar_TextChanged(object sender, EventArgs e)
        {
            lbFecha.Visible = false;
            string buscar = txtfBuscar.Text.Trim();
            await cargarMovimientoInterfazAsync(buscar);
        }

        private async void cbFiltrado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFiltrado.Text == "Fecha")
            {
                EntreFechas entreFechas = new EntreFechas();
                entreFechas.ShowDialog();

                if (entreFechas.AnyioAnt != null || entreFechas.MesAnt != null || entreFechas.DiaAnt != null || entreFechas.AnyioDesp != null || entreFechas.MesDesp != null || entreFechas.DiaDesp != null)
                {
                    var fechaDesde = new DateTime(int.Parse(entreFechas.AnyioAnt), int.Parse(entreFechas.MesAnt), int.Parse(entreFechas.DiaAnt));
                    var fechaHasta = new DateTime(int.Parse(entreFechas.AnyioDesp), int.Parse(entreFechas.MesDesp), int.Parse(entreFechas.DiaDesp));

                    lbFecha.Text = $"Desde: {fechaDesde:dd/MM/yyyy}     Hasta: {fechaHasta:dd/MM/yyyy}";
                    await cargarFiltradoMovimiento(fechaDesde, fechaHasta);
                    lbFecha.Visible = true;
                }
            }
            else
            {
                lbFecha.Visible = false;
            }
        }

        private void cbFiltrado_Click(object sender, EventArgs e)
        {
            if (cbFiltrado.Text == "Filtrado")
            {
                cbFiltrado.Items.RemoveAt(0);
            }
        }

        private void txtfBuscar_Enter(object sender, EventArgs e)
        {
        }
    }
}
