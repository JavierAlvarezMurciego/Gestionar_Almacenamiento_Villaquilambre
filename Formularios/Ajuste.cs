using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class Ajuste : Form
    {
        private PantallaPrincipal pantallaPrincipal;
        public Ajuste()
        {
            this.StartPosition = FormStartPosition.CenterScreen; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
        }

        private void bCambiarContra_Click(object sender, EventArgs e)
        {
            CambiarContrasenya cambiarContrasenya = new CambiarContrasenya();
            cambiarContrasenya.ShowDialog();
        }

        public void bCambiarUsuario_Click(object sender, EventArgs e)
        {
            Application.Restart(); // Reinicio la app para cambiar de usuario
        }
    }
}
