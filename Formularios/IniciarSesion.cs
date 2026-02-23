using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Formularios;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;



namespace Gestionar_Almacen_Mejorado
{
    public partial class IniciarSesion : Form
    {
        private readonly InterfazUsuario repositorio;
        public IniciarSesion()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
            txtfNom.PlaceholderText = "Nombre y Apellido"; // Texto orientativo que aparece en el textbox y se quita cuando vas a meter datos
            txtfContra.PlaceholderText = "Contraseña"; // Texto orientativo que aparece en el textbox y se quita cuando vas a meter datos
            var opciones = new DbContextOptionsBuilder<AlmacenamientoContexto>()
              .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog = inventario_obra;Integrated Security=True;")
              .Options;

            var contexto = new AlmacenamientoContexto(opciones);
            repositorio = new RepositorioUsuario(contexto);
        }

        private void IniciarSesion_Load(object sender, EventArgs e)
        {
            //txtfNom.Text = "";
            //txtfContra.Text = "";
        }
        private async void bIniciar_Click(object sender, EventArgs e)
        {
            string nomAp = txtfNom.Text; // Ya acepta acentos debido al método ObtenerUsuario de la clase InterfazUsuario
            string contrasenya = txtfContra.Text;
            //Inicio de sesión se activará cuando el usuario y la contraseña sean correctos
            PantallaPrincipal pantallaPrincipal = new PantallaPrincipal();

            ContrasenyaSegura contra = new ContrasenyaSegura();
            string hashIngresado = contra.CrearHashSHA256(contrasenya);
            string hashDefecto = contra.CrearHashSHA256("12345"); // Contraseña por defecto
            UsuarioDTO usuario = await repositorio.ObtenerUsuario(nomAp, hashIngresado);
            try
            {
                if (txtfNom.Text == "" || txtfContra.Text == "")
                {
                    MessageBox.Show("Introduce los datos dentro del campo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MiValorId.ValorCompartidoNombreCompleto = txtfNom.Text;
                    if (usuario != null)
                    {
                        if (hashIngresado == hashDefecto)
                        {
                            CambiarContrasenya cambiarContrasenya = new CambiarContrasenya();
                            cambiarContrasenya.ShowDialog();
                            if (cambiarContrasenya.DialogResult == DialogResult.OK)
                            {
                                MiValorId.ValorCompartidoIdUsuario = usuario.Id; // Guardo el id en mi variable estática
                                this.Visible = false;
                            }
                        }
                        else
                        {
                            MiValorId.ValorCompartidoIdUsuario = usuario.Id; // Guardo el id en mi variable estática
                            this.Visible = false;
                            pantallaPrincipal.ShowDialog();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nombre, apellido o contraseña incorrectos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtfNom.Text = "";
                        txtfContra.Text = "";
                    }
                }
            }
            catch (Exception ex) 
            { 
                Debug.WriteLine("La excepción es: " + ex);
            }


        }

        private void Registrarse_Click(object sender, EventArgs e)
        {
            if (txtfContra.Text == "" || txtfNom.Text == "")
            {
                Registro registro = new Registro();
                registro.ShowDialog();
            }
            else
            {
                MessageBox.Show("Si quiere registrarse deje vacío los campos del nombre y contraseña", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
