using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.IdentityModel.Tokens;

namespace Gestionar_Almacen_Mejorado
{
    public partial class Historial : Form
    {
        public Historial()
        {
            InitializeComponent();
            txtfBuscar.PlaceholderText = "Búsqueda de cualquier campo en el historial";
        }

        public async Task cargarHistMercancia(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazHistMercancia interfaz = new RepositorioHistMercado(contexto);

            var hist = await interfaz.ObtenerHistorialMercado(filtro);
            var nomTablaHisMer = NombreTabla.ObtenerNombreNuevo<HistorialMer>(contexto);

            //dtHistorial.Rows.Clear();

            //Añado los datos a una nueva fila en el historial
            foreach (var h in hist)
            {
                dtHistorial.Rows.Add(h.IdProd, "", "", h.IdHist, h.IdUsuario, h.Nombre + " " + h.Apellido, nomTablaHisMer, h.FechaHora, h.Cambios);
            }

            //Añado los cambios del historial al princicipio ordenado de mas reciente a mas antigüo
            dtHistorial.Sort(dtHistorial.Columns["Fecha_Hora"], System.ComponentModel.ListSortDirection.Descending);
        }
        public async Task cargarHistFam(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazHistFam interfaz = new RepositorioHistFam(contexto);

            var hist = await interfaz.ObtenerHistFam(filtro);
            var nomTablaHisFam = NombreTabla.ObtenerNombreNuevo<HistorialFam>(contexto);

            //dtHistorial.Rows.Clear();

            //Añado los datos a una nueva fila en el historial
            foreach (var h in hist)
            {
                dtHistorial.Rows.Add(h.IdCat, "", "", h.IdHist, h.IdUsuario, h.Nombre + " " + h.Apellido, nomTablaHisFam, h.FechaHora, h.Cambios);
            }

            //Añado los cambios del historial al princicipio ordenado de mas reciente a mas antigüo
            dtHistorial.Sort(dtHistorial.Columns["Fecha_Hora"], System.ComponentModel.ListSortDirection.Descending);
        }

        public async Task cargarHistSubFam(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazHistSubFam interfaz = new RepositorioHistSubFam(contexto);

            var hist = await interfaz.ObtenerHistSubFam(filtro);
            var nomTablaHisSubFam = NombreTabla.ObtenerNombreNuevo<HistorialSubfam>(contexto);

            //dtHistorial.Rows.Clear();

            //Añado los datos a una nueva fila en el historial
            foreach (var h in hist)
            {
                dtHistorial.Rows.Add(h.IdSubCat, "", "", h.IdHist, h.IdUsuario, h.Nombre + " " + h.Apellido, nomTablaHisSubFam, h.FechaHora, h.Cambios);
            }

            //Añado los cambios del historial al princicipio ordenado de mas reciente a mas antigüo
            dtHistorial.Sort(dtHistorial.Columns["Fecha_Hora"], System.ComponentModel.ListSortDirection.Descending);

        }

        public async Task cargarHistMov(string filtro = "")
        {
            var fabrica = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = fabrica.CreateDbContext(Array.Empty<string>());

            InterfazHistMov interfaz = new RepositorioHistMov(contexto);

            var hist = await interfaz.ObtenerHistorial2(filtro);
            var nomTablaHisMov = NombreTabla.ObtenerNombreNuevo<HistorialMov>(contexto);

            //dtHistorial.Rows.Clear();

            //Añado los datos a una nueva fila en el historial
            foreach (var h in hist)
            {
                dtHistorial.Rows.Add(h.IdDetMov, h.IdDetMer, h.IdProd, h.IdHist, h.IdUsuario, h.Nombre + " " + h.Apellido, nomTablaHisMov, h.FechaHora, h.Cambios);
            }

            //Añado los cambios del historial al princicipio ordenado de mas reciente a mas antigüo
            dtHistorial.Sort(dtHistorial.Columns["Fecha_Hora"], System.ComponentModel.ListSortDirection.Descending);
        }

        private async void Historial_Load(object sender, EventArgs e)
        {
            await cargarHistFam();
            await cargarHistSubFam();
            await cargarHistMercancia();
            await cargarHistMov();

        }

        private async void txtfBuscar_TextChanged(object sender, EventArgs e)
        {
            //Filtrado solo por nombre y apellido (Nombre completo)
            string buscar = txtfBuscar.Text.Trim();
            dtHistorial.Rows.Clear();
            
            if (txtfBuscar.Text.IsNullOrEmpty())
            {
                dtHistorial.Rows.Clear();
                await cargarHistFam();
                await cargarHistSubFam();
                await cargarHistMercancia();
                await cargarHistMov();
            }
            else if(txtfBuscar.Text.Equals("Familia") || txtfBuscar.Text.Equals("familia")) {
                dtHistorial.Rows.Clear();
                await cargarHistFam();
            }
            else if(txtfBuscar.Text.Equals("Subfamilia") || txtfBuscar.Text.Equals("subfamilia")) {
                dtHistorial.Rows.Clear();
                await cargarHistSubFam();
            }
            else if(txtfBuscar.Text.Equals("Producto") || txtfBuscar.Text.Equals("producto")) {
                dtHistorial.Rows.Clear();
                await cargarHistMercancia();
            }
            else if (txtfBuscar.Text.Equals("Movimiento") || txtfBuscar.Text.Equals("movimiento"))
            {
                dtHistorial.Rows.Clear();
                await cargarHistMov();
            }
            else
            {
                await cargarHistFam(buscar);
                await cargarHistSubFam(buscar);
                await cargarHistMercancia(buscar);
                await cargarHistMov(buscar);
            }

        }
    }
}
