namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class Usu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnl = new Panel();
            txtfBuscar = new TextBox();
            dtUsuario = new DataGridView();
            Id_usuario = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Apellido = new DataGridViewTextBoxColumn();
            Sw_Administrador = new DataGridViewTextBoxColumn();
            opcion_Usuario = new DataGridViewTextBoxColumn();
            pnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtUsuario).BeginInit();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.BackColor = Color.AliceBlue;
            pnl.Controls.Add(txtfBuscar);
            pnl.Controls.Add(dtUsuario);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(800, 447);
            pnl.TabIndex = 0;
            // 
            // txtfBuscar
            // 
            txtfBuscar.Font = new Font("Segoe UI", 16F);
            txtfBuscar.Location = new Point(44, 32);
            txtfBuscar.Multiline = true;
            txtfBuscar.Name = "txtfBuscar";
            txtfBuscar.Size = new Size(633, 37);
            txtfBuscar.TabIndex = 1;
            txtfBuscar.TextChanged += txtfBuscar_TextChanged;
            // 
            // dtUsuario
            // 
            dtUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtUsuario.BackgroundColor = Color.AliceBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.PapayaWhip;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtUsuario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtUsuario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtUsuario.Columns.AddRange(new DataGridViewColumn[] { Id_usuario, Nombre, Apellido, Sw_Administrador, opcion_Usuario });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dtUsuario.DefaultCellStyle = dataGridViewCellStyle2;
            dtUsuario.EnableHeadersVisualStyles = false;
            dtUsuario.Location = new Point(0, 107);
            dtUsuario.Name = "dtUsuario";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dtUsuario.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dtUsuario.Size = new Size(800, 340);
            dtUsuario.TabIndex = 2;
            dtUsuario.CellClick += dtUsuario_CellClick;
            dtUsuario.CellPainting += dtUsuario_CellPainting;
            // 
            // Id_usuario
            // 
            Id_usuario.HeaderText = "Id";
            Id_usuario.Name = "Id_usuario";
            Id_usuario.ReadOnly = true;
            Id_usuario.Visible = false;
            // 
            // Nombre
            // 
            Nombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Apellido
            // 
            Apellido.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Apellido.HeaderText = "Apellido";
            Apellido.Name = "Apellido";
            Apellido.ReadOnly = true;
            // 
            // Sw_Administrador
            // 
            Sw_Administrador.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Sw_Administrador.HeaderText = "Administrador";
            Sw_Administrador.Name = "Sw_Administrador";
            Sw_Administrador.ReadOnly = true;
            // 
            // opcion_Usuario
            // 
            opcion_Usuario.HeaderText = "Opciones";
            opcion_Usuario.Name = "opcion_Usuario";
            opcion_Usuario.ReadOnly = true;
            // 
            // Usu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 447);
            Controls.Add(pnl);
            Name = "Usu";
            Text = "Usuario";
            Load += Usuario_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtUsuario).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private DataGridView dtUsuario;
        private TextBox txtfBuscar;
        private DataGridViewTextBoxColumn Id_usuario;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Apellido;
        private DataGridViewTextBoxColumn Sw_Administrador;
        private DataGridViewTextBoxColumn opcion_Usuario;
    }
}