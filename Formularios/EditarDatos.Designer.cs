namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class EditarDatos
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
            cbTipUni = new ComboBox();
            bCancelar = new Button();
            bAceptar = new Button();
            txtfDescripcion = new TextBox();
            lbTipUni = new Label();
            txtfControlStock = new TextBox();
            lbControlStock = new Label();
            lbDescripcion = new Label();
            txtfNom = new TextBox();
            lbNom = new Label();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(cbTipUni);
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(txtfDescripcion);
            pnl.Controls.Add(lbTipUni);
            pnl.Controls.Add(txtfControlStock);
            pnl.Controls.Add(lbControlStock);
            pnl.Controls.Add(lbDescripcion);
            pnl.Controls.Add(txtfNom);
            pnl.Controls.Add(lbNom);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(389, 310);
            pnl.TabIndex = 0;
            // 
            // cbTipUni
            // 
            cbTipUni.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTipUni.Font = new Font("Segoe UI", 14F);
            cbTipUni.FormattingEnabled = true;
            cbTipUni.Location = new Point(210, 201);
            cbTipUni.Name = "cbTipUni";
            cbTipUni.Size = new Size(165, 33);
            cbTipUni.TabIndex = 4;
            cbTipUni.SelectedIndexChanged += cbTipUni_SelectedIndexChanged;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(274, 259);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 6;
            bCancelar.Text = "Cancelar";
            bCancelar.UseVisualStyleBackColor = true;
            bCancelar.Click += bCancelar_Click;
            // 
            // bAceptar
            // 
            bAceptar.Font = new Font("Segoe UI", 12F);
            bAceptar.Location = new Point(12, 259);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 5;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // txtfDescripcion
            // 
            txtfDescripcion.Font = new Font("Segoe UI", 14F);
            txtfDescripcion.Location = new Point(210, 58);
            txtfDescripcion.Multiline = true;
            txtfDescripcion.Name = "txtfDescripcion";
            txtfDescripcion.Size = new Size(166, 67);
            txtfDescripcion.TabIndex = 2;
            txtfDescripcion.Leave += txtfDescripcion_Leave;
            // 
            // lbTipUni
            // 
            lbTipUni.AutoSize = true;
            lbTipUni.Font = new Font("Segoe UI", 16F);
            lbTipUni.Location = new Point(12, 204);
            lbTipUni.Name = "lbTipUni";
            lbTipUni.Size = new Size(194, 30);
            lbTipUni.TabIndex = 6;
            lbTipUni.Text = "Tipos de unidades:";
            // 
            // txtfControlStock
            // 
            txtfControlStock.Font = new Font("Segoe UI", 14F);
            txtfControlStock.Location = new Point(210, 144);
            txtfControlStock.Multiline = true;
            txtfControlStock.Name = "txtfControlStock";
            txtfControlStock.Size = new Size(65, 33);
            txtfControlStock.TabIndex = 3;
            txtfControlStock.Leave += txtControlStock_Leave;
            // 
            // lbControlStock
            // 
            lbControlStock.AutoSize = true;
            lbControlStock.Font = new Font("Segoe UI", 16F);
            lbControlStock.Location = new Point(12, 147);
            lbControlStock.Name = "lbControlStock";
            lbControlStock.Size = new Size(148, 30);
            lbControlStock.TabIndex = 4;
            lbControlStock.Text = "Control Stock:";
            // 
            // lbDescripcion
            // 
            lbDescripcion.AutoSize = true;
            lbDescripcion.Font = new Font("Segoe UI", 16F);
            lbDescripcion.Location = new Point(12, 58);
            lbDescripcion.Name = "lbDescripcion";
            lbDescripcion.Size = new Size(130, 30);
            lbDescripcion.TabIndex = 2;
            lbDescripcion.Text = "Descripción:";
            // 
            // txtfNom
            // 
            txtfNom.Font = new Font("Segoe UI", 14F);
            txtfNom.Location = new Point(210, 9);
            txtfNom.Multiline = true;
            txtfNom.Name = "txtfNom";
            txtfNom.Size = new Size(165, 33);
            txtfNom.TabIndex = 1;
            txtfNom.Leave += txtfNom_Leave;
            // 
            // lbNom
            // 
            lbNom.AutoSize = true;
            lbNom.Font = new Font("Segoe UI", 16F);
            lbNom.Location = new Point(12, 12);
            lbNom.Name = "lbNom";
            lbNom.Size = new Size(99, 30);
            lbNom.TabIndex = 0;
            lbNom.Text = "Nombre:";
            // 
            // EditarDatos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 310);
            Controls.Add(pnl);
            Name = "EditarDatos";
            Text = "Añadir Datos";
            Load += EditarDatos_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private TextBox txtfNom;
        private Label lbNom;
        private TextBox txtfDescripcion;
        private Label lbDescripcion;
        private Label lbTipUni;
        private TextBox txtfControlStock;
        private Label lbControlStock;
        private Button bAceptar;
        private Button bCancelar;
        private ComboBox cbTipUni;
    }
}