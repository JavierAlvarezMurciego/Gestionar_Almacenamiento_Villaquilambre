using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.Interfaces;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class Usu : Form
    {
        private Producto producto;
        private int? idUsuario;
        public Usu()
        {
            InitializeComponent();
            txtfBuscar.PlaceholderText = "Buscar usuario"; // Texto orientativo que aparece en el textbox y se quita cuando vas a meter datos
            producto = new Producto();
        }

        private async Task cargarUsuarios(string filtro = "")
        {
            var factory = new FabricaAlmacenamientoContexto(); // Clase que contiene el nombre de acceso a la base de datos
            using var contexto = factory.CreateDbContext(Array.Empty<string>());

            InterfazUsuario interfaz = new RepositorioUsuario(contexto);

            var usu = await interfaz.ObtenerUsuarios(filtro);

            dtUsuario.Rows.Clear(); // Limpiar las busquedas anteriores

            foreach (var u in usu)
            {
                dtUsuario.Rows.Add(u.Id, u.Nombre, u.Apellido, u.Sw_Administrador);
            }

            // Decir si es un administrador o no
            foreach (DataGridViewRow fila in dtUsuario.Rows)
            {
                if (fila.Cells["Sw_Administrador"].Value != null &&
                    fila.Cells["Sw_Administrador"].Value.ToString().Equals("true", StringComparison.OrdinalIgnoreCase))
                {
                    fila.Cells["Sw_Administrador"].Value = "Sí";
                }
                if (fila.Cells["Sw_Administrador"].Value != null &&
                   fila.Cells["Sw_Administrador"].Value.ToString().Equals("false", StringComparison.OrdinalIgnoreCase))
                {
                    fila.Cells["Sw_Administrador"].Value = "No";
                }
            }
        }

        private async void Usuario_Load(object sender, EventArgs e)
        {
            await cargarUsuarios();
        }

        private async void txtfBuscar_TextChanged(object sender, EventArgs e)
        {
            // Filtrado por nombre y apellido
            string buscar = txtfBuscar.Text.Trim();
            dtUsuario.Rows.Clear();

            if (txtfBuscar.Text.IsNullOrEmpty())
            {
                await cargarUsuarios();   
            }
            else 
            {
                await cargarUsuarios(buscar);
            }
        }

        private void dtUsuario_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtUsuario.Columns["opcion_Usuario"].Index)
            {
                producto.pintarIconosEnCelda(e); // Método que contiene y pinta los iconos añadir, editar y eliminar
            }
        }

        private async void dtUsuario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtUsuario.Columns["opcion_Usuario"].Index)
            {
                // Cojo el id a través del valor que obtengo del índice de la fila seleccionada
                idUsuario = Convert.ToInt32(dtUsuario.Rows[e.RowIndex].Cells["Id_usuario"].Value);
                MiValorId.ValorCompartidoIdUsuario = idUsuario.Value; // Le asigno el id de a mi variable estática

                Rectangle celda = dtUsuario.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                int tam_icon = 16;
                int espaciado = 10;
                int anchura_total = (tam_icon * 3) + (espaciado * 2) - espaciado;

                int ix = celda.Left + (celda.Width - anchura_total) / 2;
                int ratonx = dtUsuario.PointToClient(Cursor.Position).X;
                int rx = ratonx - ix;

                // Cojo el índice de mi fila para saber en que fila estoy y después hacer los cambios desde ahí
                DataGridViewRow filaSelec = dtUsuario.Rows[e.RowIndex];

                if (rx >= 0 && rx < tam_icon) // Icono añadir usuario
                {
                    AnyadirUsuario anyadir = new AnyadirUsuario();
                    anyadir.ShowDialog();
                    await cargarUsuarios();
                }
                else if (rx >= tam_icon + espaciado && rx < 2 * tam_icon + espaciado) // Icono editar usuario
                {
                    try
                    {
                        if (filaSelec.Cells["Nombre"].Value == null)
                        {
                            MessageBox.Show("No se puede editar ya que no hay datos en la fila del usuario", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            string? nombre = filaSelec.Cells["Nombre"].Value.ToString();
                            string? apellido = filaSelec.Cells["Apellido"].Value.ToString();

                            EditarUsuario edit = new EditarUsuario();
                            edit.editarUsuario(nombre, apellido);

                            if (edit.ShowDialog() == DialogResult.OK)
                            {
                                //Paso todos los nuevos valores a la fila
                                string nuevoNom = edit.NuevoNombreUsuario;
                                filaSelec.Cells["Nombre"].Value = nuevoNom;
                                string nuevoAp = edit.NuevoApellidoUsuario;
                                filaSelec.Cells["Apellido"].Value = nuevoAp;

                                await cargarUsuarios();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puede editar ya que no hay datos en la fila del usuario", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Debug.WriteLine(ex.Message);
                    }

                }
                else if (rx >= 2 * (tam_icon + espaciado) && rx < 3 * tam_icon + 2 * espaciado) // Icono eliminar usuario
                {
                    try
                    {
                        if (filaSelec.Cells["Nombre"].Value == null)
                        {
                            MessageBox.Show("No se puede eliminar ya que no hay usuarios", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            string? nombre = filaSelec.Cells["Nombre"].Value.ToString();
                            string? apellido = filaSelec.Cells["Apellido"].Value.ToString();

                            DialogResult confirmar = MessageBox.Show($"¿Estás seguro de que deseas eliminar al usuario {nombre} {apellido}?\n"
                                , "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                            if (confirmar == DialogResult.Yes)
                            {
                                using (var contexto = new AlmacenamientoContexto())
                                {
                                    var usuario = contexto.Usuarios.Find(idUsuario);

                                    if (usuario != null)
                                    {
                                        contexto.Usuarios.Remove(usuario);

                                        int cambios = contexto.SaveChanges();

                                        if (cambios > 0)
                                        {
                                            MessageBox.Show($"Usuario {nombre} {apellido} eliminado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                            await cargarUsuarios(); // Vuelvo a cargar los datos en la tabla
                                        }
                                        else
                                        {
                                            MessageBox.Show("No se han realizado cambios");
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puede eliminar ya que no hay usuarios", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Debug.WriteLine("El error es: " + ex.Message + "y lo otro: " + ex.StackTrace);
                    }
                }
            }
        }
    }
}
