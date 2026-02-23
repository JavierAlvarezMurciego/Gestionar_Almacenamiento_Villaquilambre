namespace Gestionar_Almacen_Mejorado
{
    partial class Movimiento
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
            dtMovimiento = new DataGridView();
            Id_mov = new DataGridViewTextBoxColumn();
            Id_detmer = new DataGridViewTextBoxColumn();
            Id_org = new DataGridViewTextBoxColumn();
            Id_dest = new DataGridViewTextBoxColumn();
            categoria = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            mov_Origen = new DataGridViewTextBoxColumn();
            mov_Destino = new DataGridViewTextBoxColumn();
            fechaActual = new DataGridViewTextBoxColumn();
            opcion_Movimiento = new DataGridViewTextBoxColumn();
            Id_prod = new DataGridViewTextBoxColumn();
            txtfBuscar = new TextBox();
            pnl = new Panel();
            lbFecha = new Label();
            cbFiltrado = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dtMovimiento).BeginInit();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // dtMovimiento
            // 
            dtMovimiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtMovimiento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtMovimiento.BackgroundColor = Color.AliceBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.PapayaWhip;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtMovimiento.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtMovimiento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtMovimiento.Columns.AddRange(new DataGridViewColumn[] { Id_mov, Id_detmer, Id_org, Id_dest, categoria, Cantidad, mov_Origen, mov_Destino, fechaActual, opcion_Movimiento, Id_prod });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dtMovimiento.DefaultCellStyle = dataGridViewCellStyle2;
            dtMovimiento.EnableHeadersVisualStyles = false;
            dtMovimiento.Location = new Point(0, 97);
            dtMovimiento.Name = "dtMovimiento";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dtMovimiento.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dtMovimiento.Size = new Size(1171, 434);
            dtMovimiento.TabIndex = 3;
            dtMovimiento.CellClick += dtMovimiento_CellClick;
            dtMovimiento.CellPainting += dtMovimiento_CellPainting;
            // 
            // Id_mov
            // 
            Id_mov.HeaderText = "Id_Mov";
            Id_mov.Name = "Id_mov";
            Id_mov.Visible = false;
            // 
            // Id_detmer
            // 
            Id_detmer.HeaderText = "Id_DetMer";
            Id_detmer.Name = "Id_detmer";
            Id_detmer.Visible = false;
            // 
            // Id_org
            // 
            Id_org.HeaderText = "Id_Origen";
            Id_org.Name = "Id_org";
            Id_org.Visible = false;
            // 
            // Id_dest
            // 
            Id_dest.HeaderText = "Id_Dest";
            Id_dest.Name = "Id_dest";
            Id_dest.Visible = false;
            // 
            // categoria
            // 
            categoria.HeaderText = "Producto";
            categoria.Name = "categoria";
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            // 
            // mov_Origen
            // 
            mov_Origen.HeaderText = "Origen";
            mov_Origen.Name = "mov_Origen";
            // 
            // mov_Destino
            // 
            mov_Destino.HeaderText = "Destino";
            mov_Destino.Name = "mov_Destino";
            // 
            // fechaActual
            // 
            fechaActual.HeaderText = "Fecha";
            fechaActual.Name = "fechaActual";
            // 
            // opcion_Movimiento
            // 
            opcion_Movimiento.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            opcion_Movimiento.HeaderText = "Opción";
            opcion_Movimiento.Name = "opcion_Movimiento";
            opcion_Movimiento.ReadOnly = true;
            opcion_Movimiento.Width = 109;
            // 
            // Id_prod
            // 
            Id_prod.HeaderText = "Id_Prod";
            Id_prod.Name = "Id_prod";
            Id_prod.Visible = false;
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
            // pnl
            // 
            pnl.BackColor = Color.AliceBlue;
            pnl.Controls.Add(lbFecha);
            pnl.Controls.Add(cbFiltrado);
            pnl.Controls.Add(txtfBuscar);
            pnl.Controls.Add(dtMovimiento);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(1171, 531);
            pnl.TabIndex = 7;
            // 
            // lbFecha
            // 
            lbFecha.AutoSize = true;
            lbFecha.Font = new Font("Segoe UI", 16F);
            lbFecha.Location = new Point(928, 39);
            lbFecha.Name = "lbFecha";
            lbFecha.Size = new Size(231, 30);
            lbFecha.TabIndex = 4;
            lbFecha.Text = "De tal fecha a tal fecha";
            // 
            // cbFiltrado
            // 
            cbFiltrado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFiltrado.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbFiltrado.FormattingEnabled = true;
            cbFiltrado.Items.AddRange(new object[] { "Filtrado", "Producto", "Cantidad", "Origen", "Destino ", "Fecha" });
            cbFiltrado.Location = new Point(717, 31);
            cbFiltrado.Name = "cbFiltrado";
            cbFiltrado.Size = new Size(186, 38);
            cbFiltrado.TabIndex = 2;
            cbFiltrado.SelectedIndexChanged += cbFiltrado_SelectedIndexChanged;
            cbFiltrado.Click += cbFiltrado_Click;
            // 
            // Movimiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1171, 531);
            Controls.Add(pnl);
            Name = "Movimiento";
            Text = "Movimiento";
            Load += Movimiento_Load;
            ((System.ComponentModel.ISupportInitialize)dtMovimiento).EndInit();
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtfBuscar;
        private Panel pnl;
        private DataGridView dtMovimiento;
        private DataGridViewTextBoxColumn Id_mov;
        private DataGridViewTextBoxColumn Id_detmer;
        private DataGridViewTextBoxColumn Id_org;
        private DataGridViewTextBoxColumn Id_dest;
        private DataGridViewTextBoxColumn categoria;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn mov_Origen;
        private DataGridViewTextBoxColumn mov_Destino;
        private DataGridViewTextBoxColumn fechaActual;
        private DataGridViewTextBoxColumn opcion_Movimiento;
        private DataGridViewTextBoxColumn Id_prod;
        private ComboBox cbFiltrado;
        private Label lbFecha;
    }
}