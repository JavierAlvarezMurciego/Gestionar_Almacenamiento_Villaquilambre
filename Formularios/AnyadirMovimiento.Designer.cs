namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class AnyadirMovimiento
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
            pnl = new Panel();
            cbDest = new ComboBox();
            lbDest = new Label();
            cbOrg = new ComboBox();
            cbNombre = new ComboBox();
            lbSubCategoria = new Label();
            lbCategoria = new Label();
            cbSubCategoria = new ComboBox();
            cbCategoria = new ComboBox();
            lbOrigen = new Label();
            bCancelar = new Button();
            bAceptar = new Button();
            txtfCant = new TextBox();
            lbCantidadMov = new Label();
            lbNomMov = new Label();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(cbDest);
            pnl.Controls.Add(lbDest);
            pnl.Controls.Add(cbOrg);
            pnl.Controls.Add(cbNombre);
            pnl.Controls.Add(lbSubCategoria);
            pnl.Controls.Add(lbCategoria);
            pnl.Controls.Add(cbSubCategoria);
            pnl.Controls.Add(cbCategoria);
            pnl.Controls.Add(lbOrigen);
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(txtfCant);
            pnl.Controls.Add(lbCantidadMov);
            pnl.Controls.Add(lbNomMov);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(429, 419);
            pnl.TabIndex = 0;
            // 
            // cbDest
            // 
            cbDest.Font = new Font("Segoe UI", 14F);
            cbDest.FormattingEnabled = true;
            cbDest.Location = new Point(187, 299);
            cbDest.Name = "cbDest";
            cbDest.Size = new Size(230, 33);
            cbDest.TabIndex = 6;
            cbDest.SelectedIndexChanged += cbDest_SelectedIndexChanged;
            cbDest.TextUpdate += cbDest_TextUpdate;
            cbDest.Leave += cbDest_Leave;
            // 
            // lbDest
            // 
            lbDest.AutoSize = true;
            lbDest.Font = new Font("Segoe UI", 16F);
            lbDest.Location = new Point(12, 302);
            lbDest.Name = "lbDest";
            lbDest.Size = new Size(91, 30);
            lbDest.TabIndex = 41;
            lbDest.Text = "Destino:";
            // 
            // cbOrg
            // 
            cbOrg.Font = new Font("Segoe UI", 14F);
            cbOrg.FormattingEnabled = true;
            cbOrg.Location = new Point(187, 239);
            cbOrg.Name = "cbOrg";
            cbOrg.Size = new Size(230, 33);
            cbOrg.TabIndex = 5;
            cbOrg.SelectedIndexChanged += cbOrg_SelectedIndexChanged;
            cbOrg.TextUpdate += cbOrg_TextUpdate;
            cbOrg.Leave += cbOrg_Leave;
            // 
            // cbNombre
            // 
            cbNombre.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNombre.Font = new Font("Segoe UI", 14F);
            cbNombre.FormattingEnabled = true;
            cbNombre.Location = new Point(187, 126);
            cbNombre.Name = "cbNombre";
            cbNombre.Size = new Size(230, 33);
            cbNombre.TabIndex = 3;
            cbNombre.SelectedIndexChanged += cbNombre_SelectedIndexChanged;
            // 
            // lbSubCategoria
            // 
            lbSubCategoria.AutoSize = true;
            lbSubCategoria.Font = new Font("Segoe UI", 16F);
            lbSubCategoria.Location = new Point(12, 69);
            lbSubCategoria.Name = "lbSubCategoria";
            lbSubCategoria.Size = new Size(145, 30);
            lbSubCategoria.TabIndex = 38;
            lbSubCategoria.Text = "Subcategoría:";
            // 
            // lbCategoria
            // 
            lbCategoria.AutoSize = true;
            lbCategoria.Font = new Font("Segoe UI", 16F);
            lbCategoria.Location = new Point(14, 12);
            lbCategoria.Name = "lbCategoria";
            lbCategoria.Size = new Size(112, 30);
            lbCategoria.TabIndex = 37;
            lbCategoria.Text = "Categoría:";
            // 
            // cbSubCategoria
            // 
            cbSubCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSubCategoria.Font = new Font("Segoe UI", 14F);
            cbSubCategoria.FormattingEnabled = true;
            cbSubCategoria.Location = new Point(187, 66);
            cbSubCategoria.Name = "cbSubCategoria";
            cbSubCategoria.Size = new Size(230, 33);
            cbSubCategoria.TabIndex = 2;
            cbSubCategoria.SelectedIndexChanged += cbSubCategoria_SelectedIndexChanged;
            // 
            // cbCategoria
            // 
            cbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategoria.Font = new Font("Segoe UI", 14F);
            cbCategoria.FormattingEnabled = true;
            cbCategoria.Location = new Point(187, 9);
            cbCategoria.Name = "cbCategoria";
            cbCategoria.RightToLeft = RightToLeft.No;
            cbCategoria.Size = new Size(230, 33);
            cbCategoria.TabIndex = 1;
            cbCategoria.SelectedIndexChanged += cbCategoria_SelectedIndexChanged;
            // 
            // lbOrigen
            // 
            lbOrigen.AutoSize = true;
            lbOrigen.Font = new Font("Segoe UI", 16F);
            lbOrigen.Location = new Point(12, 242);
            lbOrigen.Name = "lbOrigen";
            lbOrigen.Size = new Size(85, 30);
            lbOrigen.TabIndex = 33;
            lbOrigen.Text = "Origen:";
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(316, 368);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 8;
            bCancelar.Text = "Cancelar";
            bCancelar.UseVisualStyleBackColor = true;
            bCancelar.Click += bCancelar_Click;
            // 
            // bAceptar
            // 
            bAceptar.Font = new Font("Segoe UI", 12F);
            bAceptar.Location = new Point(12, 368);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 7;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // txtfCant
            // 
            txtfCant.Font = new Font("Segoe UI", 14F);
            txtfCant.Location = new Point(187, 182);
            txtfCant.Multiline = true;
            txtfCant.Name = "txtfCant";
            txtfCant.Size = new Size(65, 33);
            txtfCant.TabIndex = 4;
            txtfCant.Leave += txtfCant_Leave;
            // 
            // lbCantidadMov
            // 
            lbCantidadMov.AutoSize = true;
            lbCantidadMov.Font = new Font("Segoe UI", 16F);
            lbCantidadMov.Location = new Point(12, 185);
            lbCantidadMov.Name = "lbCantidadMov";
            lbCantidadMov.Size = new Size(104, 30);
            lbCantidadMov.TabIndex = 27;
            lbCantidadMov.Text = "Cantidad:";
            // 
            // lbNomMov
            // 
            lbNomMov.AutoSize = true;
            lbNomMov.Font = new Font("Segoe UI", 16F);
            lbNomMov.Location = new Point(12, 129);
            lbNomMov.Name = "lbNomMov";
            lbNomMov.Size = new Size(99, 30);
            lbNomMov.TabIndex = 25;
            lbNomMov.Text = "Nombre:";
            // 
            // AnyadirMovimiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(429, 419);
            Controls.Add(pnl);
            Name = "AnyadirMovimiento";
            Text = "Añadir Movimiento";
            Load += AnyadirMovimiento_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Label lbOrigen;
        private Button bCancelar;
        private Button bAceptar;
        private TextBox txtfCant;
        private Label lbCantidadMov;
        private Label lbNomMov;
        private Label lbSubCategoria;
        private Label lbCategoria;
        private ComboBox cbSubCategoria;
        private ComboBox cbCategoria;
        private ComboBox cbNombre;
        private ComboBox cbOrg;
        private ComboBox cbDest;
        private Label lbDest;
    }
}