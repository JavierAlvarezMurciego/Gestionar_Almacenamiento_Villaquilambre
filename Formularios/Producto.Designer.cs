namespace Gestionar_Almacen_Mejorado
{
    partial class Producto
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            pnl = new Panel();
            cbFiltrado = new ComboBox();
            dtCategoria = new DataGridView();
            Id_cat = new DataGridViewTextBoxColumn();
            Categoria = new DataGridViewTextBoxColumn();
            Opcion_Categoria = new DataGridViewTextBoxColumn();
            dtSubCategoria = new DataGridView();
            Id_subcat = new DataGridViewTextBoxColumn();
            Subcategoria = new DataGridViewTextBoxColumn();
            Opcion_SubCategoria = new DataGridViewTextBoxColumn();
            dtProducto = new DataGridView();
            Id_prod = new DataGridViewTextBoxColumn();
            Nom = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            existencias = new DataGridViewTextBoxColumn();
            Id_unidad = new DataGridViewTextBoxColumn();
            Tipos_Unidades = new DataGridViewTextBoxColumn();
            Opcion_Producto = new DataGridViewTextBoxColumn();
            txtfBuscar = new TextBox();
            toolOpcion = new ToolTip(components);
            pnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtCategoria).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtSubCategoria).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtProducto).BeginInit();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.BackColor = Color.AliceBlue;
            pnl.Controls.Add(cbFiltrado);
            pnl.Controls.Add(dtCategoria);
            pnl.Controls.Add(dtSubCategoria);
            pnl.Controls.Add(dtProducto);
            pnl.Controls.Add(txtfBuscar);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(1028, 653);
            pnl.TabIndex = 0;
            // 
            // cbFiltrado
            // 
            cbFiltrado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFiltrado.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbFiltrado.FormattingEnabled = true;
            cbFiltrado.Items.AddRange(new object[] { "Filtrado", "Categoría", "Subcategoría", "Producto" });
            cbFiltrado.Location = new Point(717, 31);
            cbFiltrado.Name = "cbFiltrado";
            cbFiltrado.Size = new Size(186, 38);
            cbFiltrado.TabIndex = 1;
            cbFiltrado.Click += cbFiltrado_Click;
            // 
            // dtCategoria
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtCategoria.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dtCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtCategoria.BackgroundColor = Color.AliceBlue;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.PapayaWhip;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.Control;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dtCategoria.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dtCategoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtCategoria.Columns.AddRange(new DataGridViewColumn[] { Id_cat, Categoria, Opcion_Categoria });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dtCategoria.DefaultCellStyle = dataGridViewCellStyle4;
            dtCategoria.EnableHeadersVisualStyles = false;
            dtCategoria.Location = new Point(0, 92);
            dtCategoria.Name = "dtCategoria";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dtCategoria.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dtCategoria.Size = new Size(1028, 160);
            dtCategoria.TabIndex = 2;
            dtCategoria.CellClick += dtCategoria_CellClick;
            dtCategoria.CellPainting += dtCategoria_CellPainting;
            // 
            // Id_cat
            // 
            Id_cat.HeaderText = "Id";
            Id_cat.Name = "Id_cat";
            Id_cat.ReadOnly = true;
            Id_cat.Visible = false;
            // 
            // Categoria
            // 
            Categoria.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Categoria.DefaultCellStyle = dataGridViewCellStyle3;
            Categoria.HeaderText = "Categoría";
            Categoria.Name = "Categoria";
            Categoria.ReadOnly = true;
            // 
            // Opcion_Categoria
            // 
            Opcion_Categoria.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Opcion_Categoria.HeaderText = "Opción";
            Opcion_Categoria.Name = "Opcion_Categoria";
            Opcion_Categoria.ReadOnly = true;
            Opcion_Categoria.Width = 95;
            // 
            // dtSubCategoria
            // 
            dtSubCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtSubCategoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtSubCategoria.BackgroundColor = Color.AliceBlue;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.PapayaWhip;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dtSubCategoria.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dtSubCategoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtSubCategoria.Columns.AddRange(new DataGridViewColumn[] { Id_subcat, Subcategoria, Opcion_SubCategoria });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dtSubCategoria.DefaultCellStyle = dataGridViewCellStyle8;
            dtSubCategoria.EnableHeadersVisualStyles = false;
            dtSubCategoria.Location = new Point(0, 268);
            dtSubCategoria.Name = "dtSubCategoria";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dtSubCategoria.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dtSubCategoria.Size = new Size(1028, 160);
            dtSubCategoria.TabIndex = 3;
            dtSubCategoria.CellClick += dtSubcategoria_CellClick;
            dtSubCategoria.CellPainting += dtSubCategoria_CellPainting;
            // 
            // Id_subcat
            // 
            Id_subcat.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Id_subcat.FillWeight = 49.03823F;
            Id_subcat.HeaderText = "Id";
            Id_subcat.Name = "Id_subcat";
            Id_subcat.ReadOnly = true;
            Id_subcat.Visible = false;
            // 
            // Subcategoria
            // 
            Subcategoria.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Subcategoria.DefaultCellStyle = dataGridViewCellStyle7;
            Subcategoria.FillWeight = 50.9997559F;
            Subcategoria.HeaderText = "SubCategoría";
            Subcategoria.Name = "Subcategoria";
            Subcategoria.ReadOnly = true;
            // 
            // Opcion_SubCategoria
            // 
            Opcion_SubCategoria.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Opcion_SubCategoria.FillWeight = 15.2031317F;
            Opcion_SubCategoria.HeaderText = "Opción";
            Opcion_SubCategoria.Name = "Opcion_SubCategoria";
            Opcion_SubCategoria.ReadOnly = true;
            Opcion_SubCategoria.Width = 95;
            // 
            // dtProducto
            // 
            dtProducto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtProducto.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtProducto.BackgroundColor = Color.AliceBlue;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.PapayaWhip;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle10.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
            dtProducto.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dtProducto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtProducto.Columns.AddRange(new DataGridViewColumn[] { Id_prod, Nom, Descripcion, existencias, Id_unidad, Tipos_Unidades, Opcion_Producto });
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle15.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle15.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.False;
            dtProducto.DefaultCellStyle = dataGridViewCellStyle15;
            dtProducto.EnableHeadersVisualStyles = false;
            dtProducto.Location = new Point(0, 445);
            dtProducto.Name = "dtProducto";
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle16.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle16.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = DataGridViewTriState.True;
            dtProducto.RowHeadersDefaultCellStyle = dataGridViewCellStyle16;
            dtProducto.Size = new Size(1028, 208);
            dtProducto.TabIndex = 4;
            dtProducto.CellClick += dtProducto_CellClick;
            dtProducto.CellPainting += dtProducto_CellPainting;
            // 
            // Id_prod
            // 
            Id_prod.HeaderText = "Id";
            Id_prod.Name = "Id_prod";
            Id_prod.ReadOnly = true;
            Id_prod.Visible = false;
            // 
            // Nom
            // 
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Nom.DefaultCellStyle = dataGridViewCellStyle11;
            Nom.HeaderText = "Producto";
            Nom.Name = "Nom";
            Nom.ReadOnly = true;
            // 
            // Descripcion
            // 
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Descripcion.DefaultCellStyle = dataGridViewCellStyle12;
            Descripcion.HeaderText = "Descripción";
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            // 
            // existencias
            // 
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            existencias.DefaultCellStyle = dataGridViewCellStyle13;
            existencias.HeaderText = "Existencias";
            existencias.Name = "existencias";
            // 
            // Id_unidad
            // 
            Id_unidad.HeaderText = "Id_Unidad";
            Id_unidad.Name = "Id_unidad";
            Id_unidad.Visible = false;
            // 
            // Tipos_Unidades
            // 
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tipos_Unidades.DefaultCellStyle = dataGridViewCellStyle14;
            Tipos_Unidades.HeaderText = "Unidad";
            Tipos_Unidades.Name = "Tipos_Unidades";
            Tipos_Unidades.ReadOnly = true;
            // 
            // Opcion_Producto
            // 
            Opcion_Producto.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Opcion_Producto.HeaderText = "Opción";
            Opcion_Producto.Name = "Opcion_Producto";
            Opcion_Producto.ReadOnly = true;
            Opcion_Producto.Width = 95;
            // 
            // txtfBuscar
            // 
            txtfBuscar.Font = new Font("Segoe UI", 16F);
            txtfBuscar.Location = new Point(44, 32);
            txtfBuscar.Multiline = true;
            txtfBuscar.Name = "txtfBuscar";
            txtfBuscar.Size = new Size(633, 37);
            txtfBuscar.TabIndex = 0;
            txtfBuscar.TextChanged += txtfBuscar_TextChanged;
            // 
            // Producto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 653);
            Controls.Add(pnl);
            Name = "Producto";
            Text = "Producto";
            Load += Producto_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtCategoria).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtSubCategoria).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtProducto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private TextBox txtfBuscar;
        private DataGridView dtSubCategoria;
        private DataGridView dtProducto;
        private DataGridView dtCategoria;
        private ToolTip toolOpcion;
        private DataGridViewTextBoxColumn Id_subcat;
        private DataGridViewTextBoxColumn Subcategoria;
        private DataGridViewTextBoxColumn Opcion_SubCategoria;
        private DataGridViewTextBoxColumn Id_cat;
        private DataGridViewTextBoxColumn Categoria;
        private DataGridViewTextBoxColumn Opcion_Categoria;
        private DataGridViewTextBoxColumn Id_prod;
        private DataGridViewTextBoxColumn Nom;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn existencias;
        private DataGridViewTextBoxColumn Id_unidad;
        private DataGridViewTextBoxColumn Tipos_Unidades;
        private DataGridViewTextBoxColumn Opcion_Producto;
        private ComboBox cbFiltrado;
    }
}