namespace Gestionar_Almacen_Mejorado
{
    partial class PantallaPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PantallaPrincipal));
            iconProducto = new PictureBox();
            lblProducto = new Label();
            iconMovimiento = new PictureBox();
            iconHistorial = new PictureBox();
            lblHistorial = new Label();
            lblMovimiento = new Label();
            pnl = new Panel();
            tbAjustes = new TableLayoutPanel();
            lbAjustes = new Label();
            iconAjuste = new PictureBox();
            tbPerfil = new TableLayoutPanel();
            lblPerfil = new Label();
            iconPerfil = new PictureBox();
            tbProductos = new TableLayoutPanel();
            tbHistorial = new TableLayoutPanel();
            tbMovimiento = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)iconProducto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconMovimiento).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconHistorial).BeginInit();
            pnl.SuspendLayout();
            tbAjustes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconAjuste).BeginInit();
            tbPerfil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPerfil).BeginInit();
            tbProductos.SuspendLayout();
            tbHistorial.SuspendLayout();
            tbMovimiento.SuspendLayout();
            SuspendLayout();
            // 
            // iconProducto
            // 
            iconProducto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            iconProducto.Image = (Image)resources.GetObject("iconProducto.Image");
            iconProducto.Location = new Point(3, 3);
            iconProducto.Name = "iconProducto";
            iconProducto.Size = new Size(124, 82);
            iconProducto.SizeMode = PictureBoxSizeMode.CenterImage;
            iconProducto.TabIndex = 0;
            iconProducto.TabStop = false;
            iconProducto.Click += iconProducto_Click;
            iconProducto.MouseEnter += tbProductos_MouseEnter;
            iconProducto.MouseLeave += tbProductos_MouseLeave;
            // 
            // lblProducto
            // 
            lblProducto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblProducto.ForeColor = SystemColors.ControlText;
            lblProducto.Location = new Point(3, 88);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(124, 33);
            lblProducto.TabIndex = 1;
            lblProducto.Text = "Productos";
            lblProducto.TextAlign = ContentAlignment.TopCenter;
            lblProducto.Click += iconProducto_Click;
            lblProducto.MouseEnter += tbProductos_MouseEnter;
            lblProducto.MouseLeave += tbProductos_MouseLeave;
            // 
            // iconMovimiento
            // 
            iconMovimiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            iconMovimiento.Image = (Image)resources.GetObject("iconMovimiento.Image");
            iconMovimiento.Location = new Point(3, 3);
            iconMovimiento.Name = "iconMovimiento";
            iconMovimiento.Size = new Size(141, 82);
            iconMovimiento.SizeMode = PictureBoxSizeMode.CenterImage;
            iconMovimiento.TabIndex = 5;
            iconMovimiento.TabStop = false;
            iconMovimiento.Click += iconMovimiento_Click;
            iconMovimiento.MouseEnter += tbMovimiento_MouseEnter;
            iconMovimiento.MouseLeave += tbMovimiento_MouseLeave;
            // 
            // iconHistorial
            // 
            iconHistorial.Image = (Image)resources.GetObject("iconHistorial.Image");
            iconHistorial.Location = new Point(3, 3);
            iconHistorial.Name = "iconHistorial";
            iconHistorial.Size = new Size(134, 78);
            iconHistorial.SizeMode = PictureBoxSizeMode.CenterImage;
            iconHistorial.TabIndex = 4;
            iconHistorial.TabStop = false;
            iconHistorial.Click += iconHistorial_Click;
            iconHistorial.MouseEnter += tbHistorial_MouseEnter;
            iconHistorial.MouseLeave += tbHistorial_MouseLeave;
            // 
            // lblHistorial
            // 
            lblHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblHistorial.AutoSize = true;
            lblHistorial.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHistorial.ForeColor = SystemColors.ControlText;
            lblHistorial.Location = new Point(3, 88);
            lblHistorial.Name = "lblHistorial";
            lblHistorial.Size = new Size(134, 33);
            lblHistorial.TabIndex = 3;
            lblHistorial.Text = "Historial";
            lblHistorial.TextAlign = ContentAlignment.TopCenter;
            lblHistorial.Click += iconHistorial_Click;
            lblHistorial.MouseEnter += tbHistorial_MouseEnter;
            lblHistorial.MouseLeave += tbHistorial_MouseLeave;
            // 
            // lblMovimiento
            // 
            lblMovimiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblMovimiento.AutoSize = true;
            lblMovimiento.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMovimiento.ForeColor = SystemColors.ControlText;
            lblMovimiento.Location = new Point(3, 88);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Size = new Size(141, 33);
            lblMovimiento.TabIndex = 2;
            lblMovimiento.Text = "Movimientos";
            lblMovimiento.TextAlign = ContentAlignment.TopCenter;
            lblMovimiento.Click += iconMovimiento_Click;
            lblMovimiento.MouseEnter += tbMovimiento_MouseEnter;
            lblMovimiento.MouseLeave += tbMovimiento_MouseLeave;
            // 
            // pnl
            // 
            pnl.BackColor = Color.LightSteelBlue;
            pnl.Controls.Add(tbAjustes);
            pnl.Controls.Add(tbPerfil);
            pnl.Controls.Add(tbProductos);
            pnl.Controls.Add(tbHistorial);
            pnl.Controls.Add(tbMovimiento);
            pnl.Location = new Point(1, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(1106, 121);
            pnl.TabIndex = 4;
            // 
            // tbAjustes
            // 
            tbAjustes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            tbAjustes.ColumnCount = 1;
            tbAjustes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tbAjustes.Controls.Add(lbAjustes, 0, 1);
            tbAjustes.Controls.Add(iconAjuste, 0, 0);
            tbAjustes.Location = new Point(592, 0);
            tbAjustes.Name = "tbAjustes";
            tbAjustes.RowCount = 2;
            tbAjustes.RowStyles.Add(new RowStyle(SizeType.Percent, 73.04348F));
            tbAjustes.RowStyles.Add(new RowStyle(SizeType.Percent, 26.956522F));
            tbAjustes.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tbAjustes.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tbAjustes.Size = new Size(140, 121);
            tbAjustes.TabIndex = 5;
            tbAjustes.MouseEnter += tbAjustes_MouseEnter;
            tbAjustes.MouseLeave += tbAjustes_MouseLeave;
            // 
            // lbAjustes
            // 
            lbAjustes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lbAjustes.AutoSize = true;
            lbAjustes.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lbAjustes.ForeColor = SystemColors.ControlText;
            lbAjustes.Location = new Point(3, 88);
            lbAjustes.Name = "lbAjustes";
            lbAjustes.Size = new Size(134, 33);
            lbAjustes.TabIndex = 3;
            lbAjustes.Text = "Ajustes";
            lbAjustes.TextAlign = ContentAlignment.TopCenter;
            lbAjustes.Click += iconAjuste_Click;
            lbAjustes.MouseEnter += tbAjustes_MouseEnter;
            lbAjustes.MouseLeave += tbAjustes_MouseLeave;
            // 
            // iconAjuste
            // 
            iconAjuste.Image = (Image)resources.GetObject("iconAjuste.Image");
            iconAjuste.Location = new Point(3, 3);
            iconAjuste.Name = "iconAjuste";
            iconAjuste.Size = new Size(134, 78);
            iconAjuste.SizeMode = PictureBoxSizeMode.CenterImage;
            iconAjuste.TabIndex = 4;
            iconAjuste.TabStop = false;
            iconAjuste.Click += iconAjuste_Click;
            iconAjuste.MouseEnter += tbAjustes_MouseEnter;
            iconAjuste.MouseLeave += tbAjustes_MouseLeave;
            // 
            // tbPerfil
            // 
            tbPerfil.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            tbPerfil.ColumnCount = 1;
            tbPerfil.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tbPerfil.Controls.Add(lblPerfil, 0, 1);
            tbPerfil.Controls.Add(iconPerfil, 0, 0);
            tbPerfil.Location = new Point(778, 0);
            tbPerfil.Name = "tbPerfil";
            tbPerfil.RowCount = 2;
            tbPerfil.RowStyles.Add(new RowStyle(SizeType.Percent, 73.04348F));
            tbPerfil.RowStyles.Add(new RowStyle(SizeType.Percent, 26.956522F));
            tbPerfil.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tbPerfil.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tbPerfil.Size = new Size(140, 121);
            tbPerfil.TabIndex = 4;
            tbPerfil.MouseEnter += tbPerfil_MouseEnter;
            tbPerfil.MouseLeave += tbPerfil_MouseLeave;
            // 
            // lblPerfil
            // 
            lblPerfil.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblPerfil.AutoSize = true;
            lblPerfil.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPerfil.ForeColor = SystemColors.ControlText;
            lblPerfil.Location = new Point(3, 88);
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Size = new Size(134, 33);
            lblPerfil.TabIndex = 3;
            lblPerfil.Text = "Usuarios";
            lblPerfil.TextAlign = ContentAlignment.TopCenter;
            lblPerfil.Click += iconPerfil_Click;
            lblPerfil.MouseEnter += tbPerfil_MouseEnter;
            lblPerfil.MouseLeave += tbPerfil_MouseLeave;
            // 
            // iconPerfil
            // 
            iconPerfil.Image = (Image)resources.GetObject("iconPerfil.Image");
            iconPerfil.Location = new Point(3, 3);
            iconPerfil.Name = "iconPerfil";
            iconPerfil.Size = new Size(134, 78);
            iconPerfil.SizeMode = PictureBoxSizeMode.CenterImage;
            iconPerfil.TabIndex = 4;
            iconPerfil.TabStop = false;
            iconPerfil.Click += iconPerfil_Click;
            iconPerfil.MouseEnter += tbPerfil_MouseEnter;
            iconPerfil.MouseLeave += tbPerfil_MouseLeave;
            // 
            // tbProductos
            // 
            tbProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            tbProductos.ColumnCount = 1;
            tbProductos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tbProductos.Controls.Add(lblProducto, 0, 1);
            tbProductos.Controls.Add(iconProducto, 0, 0);
            tbProductos.Location = new Point(37, 0);
            tbProductos.Name = "tbProductos";
            tbProductos.RowCount = 2;
            tbProductos.RowStyles.Add(new RowStyle(SizeType.Percent, 73.04348F));
            tbProductos.RowStyles.Add(new RowStyle(SizeType.Percent, 26.956522F));
            tbProductos.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tbProductos.Size = new Size(130, 121);
            tbProductos.TabIndex = 1;
            tbProductos.MouseEnter += tbProductos_MouseEnter;
            tbProductos.MouseLeave += tbProductos_MouseLeave;
            // 
            // tbHistorial
            // 
            tbHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            tbHistorial.ColumnCount = 1;
            tbHistorial.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tbHistorial.Controls.Add(lblHistorial, 0, 1);
            tbHistorial.Controls.Add(iconHistorial, 0, 0);
            tbHistorial.Location = new Point(405, 0);
            tbHistorial.Name = "tbHistorial";
            tbHistorial.RowCount = 2;
            tbHistorial.RowStyles.Add(new RowStyle(SizeType.Percent, 73.04348F));
            tbHistorial.RowStyles.Add(new RowStyle(SizeType.Percent, 26.956522F));
            tbHistorial.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tbHistorial.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tbHistorial.Size = new Size(140, 121);
            tbHistorial.TabIndex = 3;
            tbHistorial.MouseEnter += tbHistorial_MouseEnter;
            tbHistorial.MouseLeave += tbHistorial_MouseLeave;
            // 
            // tbMovimiento
            // 
            tbMovimiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            tbMovimiento.ColumnCount = 1;
            tbMovimiento.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tbMovimiento.Controls.Add(iconMovimiento, 0, 0);
            tbMovimiento.Controls.Add(lblMovimiento, 0, 1);
            tbMovimiento.Location = new Point(213, 0);
            tbMovimiento.Name = "tbMovimiento";
            tbMovimiento.RowCount = 2;
            tbMovimiento.RowStyles.Add(new RowStyle(SizeType.Percent, 73.04348F));
            tbMovimiento.RowStyles.Add(new RowStyle(SizeType.Percent, 26.956522F));
            tbMovimiento.Size = new Size(147, 121);
            tbMovimiento.TabIndex = 2;
            tbMovimiento.MouseEnter += tbMovimiento_MouseEnter;
            tbMovimiento.MouseLeave += tbMovimiento_MouseLeave;
            // 
            // PantallaPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1108, 770);
            Controls.Add(pnl);
            IsMdiContainer = true;
            Name = "PantallaPrincipal";
            Text = "Gestionar Almacen";
            FormClosing += PantallaPrincipal_FormClosing;
            Load += PantallaPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)iconProducto).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconMovimiento).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconHistorial).EndInit();
            pnl.ResumeLayout(false);
            tbAjustes.ResumeLayout(false);
            tbAjustes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconAjuste).EndInit();
            tbPerfil.ResumeLayout(false);
            tbPerfil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPerfil).EndInit();
            tbProductos.ResumeLayout(false);
            tbProductos.PerformLayout();
            tbHistorial.ResumeLayout(false);
            tbHistorial.PerformLayout();
            tbMovimiento.ResumeLayout(false);
            tbMovimiento.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnl;
        private PictureBox iconProducto;
        private Label lblProducto;
        private Label lblMovimiento;
        private Label lblHistorial;
        private PictureBox iconHistorial;
        private PictureBox iconMovimiento;
        private TableLayoutPanel tbp;
        private TableLayoutPanel tbMovimiento;
        private TableLayoutPanel tbProductos;
        private TableLayoutPanel tbHistorial;
        private TableLayoutPanel tbPerfil;
        private Label lblPerfil;
        private PictureBox iconPerfil;
        private TableLayoutPanel tbAjustes;
        private Label lbAjustes;
        private PictureBox iconAjuste;
    }
}