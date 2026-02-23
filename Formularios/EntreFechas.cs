using Gestionar_Almacen_Mejorado.Comunes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestionar_Almacen_Mejorado.Formularios
{
    public partial class EntreFechas : Form
    {
        private string anyioActual;
        private int numMes;
        public EntreFechas()
        {
            this.StartPosition = FormStartPosition.CenterParent; // La ventana modal aparece en el centro de la pantalla
            InitializeComponent();
            DateOnly f = DateOnly.FromDateTime(DateTime.Now);
            anyioActual = f.Year.ToString();
            numMes = 0;
            numMes = Math.Clamp(numMes, 0, 12);
        }
        private void EntreFechas_Load(object sender, EventArgs e)
        {
            // Le paso el año actual por defecto a los dos textbox
            txtfAnyioAnt.Text = anyioActual;
            txtfAnyioDesp.Text = anyioActual;
        }
        private void bAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfDiaAnt.Text) || string.IsNullOrEmpty(txtfMesAnt.Text) || string.IsNullOrEmpty(txtfAnyioAnt.Text) || string.IsNullOrEmpty(txtfDiaDesp.Text)
               || string.IsNullOrEmpty(txtfMesDesp.Text) || string.IsNullOrEmpty(txtfAnyioDesp.Text))
            {
                MessageBox.Show("No puede haber campos vacíos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                this.DiaAnt = txtfDiaAnt.Text;
                this.MesAnt = txtfMesAnt.Text;
                this.AnyioAnt = txtfAnyioAnt.Text;
                this.DiaDesp = txtfDiaDesp.Text;
                this.MesDesp = txtfMesDesp.Text;
                this.AnyioDesp = txtfAnyioDesp.Text;
                Close();
            }
        }

        private void bCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtfDiaAnt_Leave(object sender, EventArgs e)
        {
            if (!txtfDiaAnt.Text.All(char.IsDigit))
            {
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo día", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfDiaAnt.Text = "";
            }

            if (txtfDiaAnt.Text.Length > 2)
            {
                MessageBox.Show("Error! No se aceptan más de dos dígitos campo día", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfDiaAnt.Text = "";
            }
            else if (txtfDiaAnt.Text.Length == 1)
            {
                txtfDiaAnt.Text = "0" + txtfDiaAnt.Text;
            }
        }

        private void txtfMesAnt_Leave(object sender, EventArgs e)
        {
            if (!txtfMesAnt.Text.All(char.IsDigit))
            {
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo mes", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfMesAnt.Text = "";
            }

            if (txtfMesAnt.Text.Length > 2)
            {
                MessageBox.Show("Error! No se aceptan más de dos dígitos campo mes", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfMesAnt.Text = "";
            }
            else if (txtfMesAnt.Text.Length == 1)
            {
                txtfMesAnt.Text = "0" + txtfMesAnt.Text;
            }

            if (!string.IsNullOrEmpty(txtfMesAnt.Text))
            {
                if (int.Parse(txtfMesAnt.Text) < 1 || int.Parse(txtfMesAnt.Text) > 12)
                {
                    MessageBox.Show("Error! Solo existen doce meses del 01 (enero) hasta el 12 (dicimebre)", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtfMesAnt.Text = "";
                }
            }
        }

        private void txtfAnyioAnt_Leave(object sender, EventArgs e)
        {
            if (!txtfAnyioAnt.Text.All(char.IsDigit))
            {
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo año", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfAnyioAnt.Text = "";
            }

            if (txtfAnyioAnt.Text.Length > 4)
            {
                MessageBox.Show("Error! No se aceptan más de dos dígitos campo año", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfAnyioAnt.Text = "";
            }
        }

        private void txtfDiaDesp_Leave(object sender, EventArgs e)
        {
            if (!txtfDiaDesp.Text.All(char.IsDigit))
            {
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo día", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfDiaDesp.Text = "";
            }

            if (txtfDiaDesp.Text.Length > 2)
            {
                MessageBox.Show("Error! No se aceptan más de dos dígitos campo día", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfDiaDesp.Text = "";
            }
            else if (txtfDiaDesp.Text.Length == 1)
            {
                txtfDiaDesp.Text = "0" + txtfDiaDesp.Text;
            }
        }

        private void txtfMesDesp_Leave(object sender, EventArgs e)
        {
            if (!txtfMesDesp.Text.All(char.IsDigit))
            {
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo mes", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfMesDesp.Text = "";
            }

            if (txtfMesDesp.Text.Length > 2)
            {
                MessageBox.Show("Error! No se aceptan más de dos dígitos campo mes", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfMesDesp.Text = "";
            }
            else if (txtfMesDesp.Text.Length == 1)
            {
                txtfMesDesp.Text = "0" + txtfMesDesp.Text;
            }

            if (!string.IsNullOrEmpty(txtfMesDesp.Text))
            {
                if (int.Parse(txtfMesDesp.Text) < 1 || int.Parse(txtfMesDesp.Text) > 12)
                {
                    MessageBox.Show("Error! Solo existen doce meses del 01 (enero) hasta el 12 (dicimebre)", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtfMesDesp.Text = "";
                }
            }
        }

        private void txtfAnyioDesp_Leave(object sender, EventArgs e)
        {
            if (!txtfAnyioDesp.Text.All(char.IsDigit))
            {
                MessageBox.Show("Error! No se aceptan letras ni símbolos en el campo año", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfAnyioDesp.Text = "";
            }

            if (txtfAnyioDesp.Text.Length > 4)
            {
                MessageBox.Show("Error! No se aceptan más de dos dígitos campo año", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfAnyioDesp.Text = "";
            }
        }

        public string DiaAnt { get; set; }
        public string MesAnt { get; set; }
        public string AnyioAnt { get; set; }
        public string DiaDesp { get; set; }
        public string MesDesp { get; set; }
        public string AnyioDesp { get; set; }
    }
}
