namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class EditarMovimiento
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
            cbNombre = new ComboBox();
            cbOrg = new ComboBox();
            lbOrg = new Label();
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
            pnl.Controls.Add(cbNombre);
            pnl.Controls.Add(cbOrg);
            pnl.Controls.Add(lbOrg);
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(txtfCant);
            pnl.Controls.Add(lbCantidadMov);
            pnl.Controls.Add(lbNomMov);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(363, 257);
            pnl.TabIndex = 1;
            // 
            // cbDest
            // 
            cbDest.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDest.Font = new Font("Segoe UI", 14F);
            cbDest.FormattingEnabled = true;
            cbDest.Location = new Point(117, 155);
            cbDest.Name = "cbDest";
            cbDest.Size = new Size(230, 33);
            cbDest.TabIndex = 4;
            cbDest.SelectedIndexChanged += cbDest_SelectedIndexChanged;
            // 
            // lbDest
            // 
            lbDest.AutoSize = true;
            lbDest.Font = new Font("Segoe UI", 16F);
            lbDest.Location = new Point(12, 158);
            lbDest.Name = "lbDest";
            lbDest.Size = new Size(91, 30);
            lbDest.TabIndex = 43;
            lbDest.Text = "Destino:";
            // 
            // cbNombre
            // 
            cbNombre.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNombre.Font = new Font("Segoe UI", 14F);
            cbNombre.FormattingEnabled = true;
            cbNombre.Location = new Point(117, 6);
            cbNombre.Name = "cbNombre";
            cbNombre.Size = new Size(230, 33);
            cbNombre.TabIndex = 1;
            cbNombre.SelectedIndexChanged += cbNombre_SelectedIndexChanged;
            // 
            // cbOrg
            // 
            cbOrg.DropDownStyle = ComboBoxStyle.DropDownList;
            cbOrg.Font = new Font("Segoe UI", 14F);
            cbOrg.FormattingEnabled = true;
            cbOrg.Location = new Point(117, 104);
            cbOrg.Name = "cbOrg";
            cbOrg.Size = new Size(230, 33);
            cbOrg.TabIndex = 3;
            cbOrg.SelectedIndexChanged += cbOrg_SelectedIndexChanged;
            // 
            // lbOrg
            // 
            lbOrg.AutoSize = true;
            lbOrg.Font = new Font("Segoe UI", 16F);
            lbOrg.Location = new Point(12, 107);
            lbOrg.Name = "lbOrg";
            lbOrg.Size = new Size(85, 30);
            lbOrg.TabIndex = 33;
            lbOrg.Text = "Origen:";
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bCancelar.Location = new Point(246, 206);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 6;
            bCancelar.Text = "Cancelar";
            bCancelar.UseVisualStyleBackColor = true;
            bCancelar.Click += bCancelar_Click;
            // 
            // bAceptar
            // 
            bAceptar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bAceptar.Location = new Point(12, 206);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 5;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // txtfCant
            // 
            txtfCant.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtfCant.Location = new Point(117, 56);
            txtfCant.Multiline = true;
            txtfCant.Name = "txtfCant";
            txtfCant.Size = new Size(65, 30);
            txtfCant.TabIndex = 2;
            txtfCant.Leave += txtfCant_Leave;
            // 
            // lbCantidadMov
            // 
            lbCantidadMov.AutoSize = true;
            lbCantidadMov.Font = new Font("Segoe UI", 16F);
            lbCantidadMov.Location = new Point(12, 56);
            lbCantidadMov.Name = "lbCantidadMov";
            lbCantidadMov.Size = new Size(104, 30);
            lbCantidadMov.TabIndex = 27;
            lbCantidadMov.Text = "Cantidad:";
            // 
            // lbNomMov
            // 
            lbNomMov.AutoSize = true;
            lbNomMov.Font = new Font("Segoe UI", 16F);
            lbNomMov.Location = new Point(12, 9);
            lbNomMov.Name = "lbNomMov";
            lbNomMov.Size = new Size(99, 30);
            lbNomMov.TabIndex = 25;
            lbNomMov.Text = "Nombre:";
            // 
            // EditarMovimiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(363, 257);
            Controls.Add(pnl);
            Name = "EditarMovimiento";
            Text = "Editar Movimiento";
            Load += EditarMovimiento_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Label lbOrg;
        private Button bCancelar;
        private Button bAceptar;
        private TextBox txtfCant;
        private Label lbCantidadMov;
        private Label lbNomMov;
        private ComboBox cbOrg;
        private ComboBox cbNombre;
        private ComboBox cbDest;
        private Label lbDest;
    }
}