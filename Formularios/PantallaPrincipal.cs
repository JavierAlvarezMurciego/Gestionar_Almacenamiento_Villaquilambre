
using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Formularios;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Gestionar_Almacen_Mejorado
{
    public partial class PantallaPrincipal : Form
    {
        private readonly InterfazUsuario repositorio;
        public PantallaPrincipal()
        {
            //this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            this.WindowState = FormWindowState.Maximized; // Para la pantalla completa
            InitializeComponent();
            pnl.Dock = DockStyle.Top;
            var opciones = new DbContextOptionsBuilder<AlmacenamientoContexto>()
             .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog = inventario_obra;Integrated Security=True;")
             .Options;

            var contexto = new AlmacenamientoContexto(opciones);
            repositorio = new RepositorioUsuario(contexto);
        }

        private async void PantallaPrincipal_Load(object sender, EventArgs e)
        {
            UsuarioDTO usuario = await repositorio.ObtenerUsuarioAdmin(MiValorId.ValorCompartidoIdUsuario);

            // Si no es administrador (true) oculto el campo perfil
            try
            {
                if (usuario.Sw_Administrador == false)
                {
                    tbPerfil.Visible = false;
                }
                else
                {
                    tbPerfil.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No hay un usuario logeado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void iconProducto_Click(object sender, EventArgs e)
        {
            Producto producto = new Producto();
            //producto.Visible = true;
            producto.MdiParent = this; // Mostrar la otra clase (Producto) en el recuadro gris del mdicontainer
            producto.FormBorderStyle = FormBorderStyle.None;
            producto.Dock = DockStyle.Fill;
            producto.Show();
            // Vacio las variables estáticas para que en el combobox no se quede guardado el texto cada vez que se pinche una opción del menú y se vuelva a productos
            MiValorId.ValorCompartidoNomCat = "";
            MiValorId.ValorCompartidoNomSubCat = "";
        }

        private void iconMovimiento_Click(object sender, EventArgs e)
        {
            Movimiento mov = new Movimiento();
            //mov.Visible = true;
            mov.MdiParent = this;  // Mostrar la otra clase (Movimiento) en el recuadro gris del mdicontainer
            mov.FormBorderStyle = FormBorderStyle.None;
            mov.Dock = DockStyle.Fill;
            mov.Show();

        }

        private void iconHistorial_Click(object sender, EventArgs e)
        {
            Historial historial = new Historial();
            //historial.Visible = true;
            historial.MdiParent = this; // Mostrar la otra clase (Historial) en el recuadro gris del mdicontainer
            historial.FormBorderStyle = FormBorderStyle.None;
            historial.Dock = DockStyle.Fill;
            historial.Show();
        }

        private void iconPerfil_Click(object sender, EventArgs e)
        {
            Usu usuario = new Usu();
            //usuario.Visible = true;
            usuario.MdiParent = this;
            usuario.FormBorderStyle = FormBorderStyle.None;
            usuario.Dock = DockStyle.Fill;
            usuario.Show();
        }

        private void iconAjuste_Click(object sender, EventArgs e)
        {
            Ajuste ajuste = new Ajuste();
            ajuste.MdiParent = this;
            ajuste.FormBorderStyle = FormBorderStyle.None;
            ajuste.Dock = DockStyle.Fill;
            ajuste.Show();
        }

        private void tbProductos_MouseEnter(object sender, EventArgs e)
        {
            tbProductos.BackColor = Color.CornflowerBlue;

        }

        private void tbProductos_MouseLeave(object sender, EventArgs e)
        {
            tbProductos.BackColor = Color.Transparent;
        }

        private void tbMovimiento_MouseEnter(object sender, EventArgs e)
        {
            tbMovimiento.BackColor = Color.CornflowerBlue;
        }

        private void tbMovimiento_MouseLeave(object sender, EventArgs e)
        {
            tbMovimiento.BackColor = Color.Transparent;
        }

        private void tbHistorial_MouseEnter(object sender, EventArgs e)
        {
            tbHistorial.BackColor = Color.CornflowerBlue;
        }

        private void tbHistorial_MouseLeave(object sender, EventArgs e)
        {
            tbHistorial.BackColor = Color.Transparent;
        }

        private void tbPerfil_MouseEnter(object sender, EventArgs e)
        {
            tbPerfil.BackColor = Color.CornflowerBlue;
        }

        private void tbPerfil_MouseLeave(object sender, EventArgs e)
        {
            tbPerfil.BackColor = Color.Transparent;
        }
        private void tbAjustes_MouseEnter(object sender, EventArgs e)
        {
            tbAjustes.BackColor = Color.CornflowerBlue;
        }

        private void tbAjustes_MouseLeave(object sender, EventArgs e)
        {
            tbAjustes.BackColor = Color.Transparent;
        }
        private void PantallaPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
