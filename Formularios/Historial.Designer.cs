namespace Gestionar_Almacen_Mejorado
{
    partial class Historial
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
            dtHistorial = new DataGridView();
            Id_prod = new DataGridViewTextBoxColumn();
            Id_detmer = new DataGridViewTextBoxColumn();
            Id_movimiento = new DataGridViewTextBoxColumn();
            Id_hist = new DataGridViewTextBoxColumn();
            Id_usuario = new DataGridViewTextBoxColumn();
            Usuario = new DataGridViewTextBoxColumn();
            TipoHistorial = new DataGridViewTextBoxColumn();
            Fecha_Hora = new DataGridViewTextBoxColumn();
            cambio = new DataGridViewTextBoxColumn();
            txtfBuscar = new TextBox();
            pnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtHistorial).BeginInit();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.BackColor = Color.AliceBlue;
            pnl.Controls.Add(dtHistorial);
            pnl.Controls.Add(txtfBuscar);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(800, 450);
            pnl.TabIndex = 0;
            // 
            // dtHistorial
            // 
            dtHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtHistorial.BackgroundColor = Color.AliceBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.PapayaWhip;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtHistorial.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtHistorial.Columns.AddRange(new DataGridViewColumn[] { Id_prod, Id_detmer, Id_movimiento, Id_hist, Id_usuario, Usuario, TipoHistorial, Fecha_Hora, cambio });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dtHistorial.DefaultCellStyle = dataGridViewCellStyle2;
            dtHistorial.EnableHeadersVisualStyles = false;
            dtHistorial.Location = new Point(0, 107);
            dtHistorial.Name = "dtHistorial";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dtHistorial.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dtHistorial.Size = new Size(800, 343);
            dtHistorial.TabIndex = 2;
            // 
            // Id_prod
            // 
            Id_prod.HeaderText = "Id_Prod";
            Id_prod.Name = "Id_prod";
            Id_prod.ReadOnly = true;
            Id_prod.Visible = false;
            Id_prod.Width = 114;
            // 
            // Id_detmer
            // 
            Id_detmer.HeaderText = "Id_DetMer";
            Id_detmer.Name = "Id_detmer";
            Id_detmer.ReadOnly = true;
            Id_detmer.Visible = false;
            // 
            // Id_movimiento
            // 
            Id_movimiento.HeaderText = "Id_Movimiento";
            Id_movimiento.Name = "Id_movimiento";
            Id_movimiento.Visible = false;
            // 
            // Id_hist
            // 
            Id_hist.HeaderText = "Id_Historial";
            Id_hist.Name = "Id_hist";
            Id_hist.Visible = false;
            // 
            // Id_usuario
            // 
            Id_usuario.HeaderText = "Id_Usuario";
            Id_usuario.Name = "Id_usuario";
            Id_usuario.Visible = false;
            // 
            // Usuario
            // 
            Usuario.FillWeight = 14.3264894F;
            Usuario.HeaderText = "Usuario";
            Usuario.Name = "Usuario";
            Usuario.ReadOnly = true;
            Usuario.Width = 210;
            // 
            // TipoHistorial
            // 
            TipoHistorial.FillWeight = 14.3264894F;
            TipoHistorial.HeaderText = "Tipo de Historial";
            TipoHistorial.Name = "TipoHistorial";
            TipoHistorial.ReadOnly = true;
            TipoHistorial.Width = 210;
            // 
            // Fecha_Hora
            // 
            Fecha_Hora.FillWeight = 363.892578F;
            Fecha_Hora.HeaderText = "Fecha y Hora";
            Fecha_Hora.Name = "Fecha_Hora";
            Fecha_Hora.ReadOnly = true;
            Fecha_Hora.Width = 210;
            // 
            // cambio
            // 
            cambio.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            cambio.FillWeight = 7.454473F;
            cambio.HeaderText = "Cambios";
            cambio.Name = "cambio";
            cambio.ReadOnly = true;
            cambio.Resizable = DataGridViewTriState.True;
            cambio.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // Historial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnl);
            Name = "Historial";
            Text = "Historial";
            Load += Historial_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtHistorial).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private TextBox txtfBuscar;
        private DataGridView dtHistorial;
        private DataGridViewTextBoxColumn Id_prod;
        private DataGridViewTextBoxColumn Id_detmer;
        private DataGridViewTextBoxColumn Id_movimiento;
        private DataGridViewTextBoxColumn Id_hist;
        private DataGridViewTextBoxColumn Id_usuario;
        private DataGridViewTextBoxColumn Usuario;
        private DataGridViewTextBoxColumn TipoHistorial;
        private DataGridViewTextBoxColumn Fecha_Hora;
        private DataGridViewTextBoxColumn cambio;
    }
}