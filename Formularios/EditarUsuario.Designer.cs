namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class EditarUsuario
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
            lbApellido = new Label();
            txtfApellido = new TextBox();
            bCancelar = new Button();
            bAceptar = new Button();
            lbNombre = new Label();
            txtfNombre = new TextBox();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(lbApellido);
            pnl.Controls.Add(txtfApellido);
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(lbNombre);
            pnl.Controls.Add(txtfNombre);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(306, 162);
            pnl.TabIndex = 4;
            // 
            // lbApellido
            // 
            lbApellido.AutoSize = true;
            lbApellido.Font = new Font("Segoe UI", 16F);
            lbApellido.Location = new Point(12, 58);
            lbApellido.Name = "lbApellido";
            lbApellido.Size = new Size(98, 30);
            lbApellido.TabIndex = 22;
            lbApellido.Text = "Apellido:";
            // 
            // txtfApellido
            // 
            txtfApellido.Font = new Font("Segoe UI", 14F);
            txtfApellido.Location = new Point(129, 58);
            txtfApellido.Multiline = true;
            txtfApellido.Name = "txtfApellido";
            txtfApellido.Size = new Size(164, 30);
            txtfApellido.TabIndex = 1;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(192, 111);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 3;
            bCancelar.Text = "Cancelar";
            bCancelar.UseVisualStyleBackColor = true;
            bCancelar.Click += bCancelar_Click;
            // 
            // bAceptar
            // 
            bAceptar.Font = new Font("Segoe UI", 12F);
            bAceptar.Location = new Point(12, 111);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 2;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // lbNombre
            // 
            lbNombre.AutoSize = true;
            lbNombre.Font = new Font("Segoe UI", 16F);
            lbNombre.Location = new Point(12, 9);
            lbNombre.Name = "lbNombre";
            lbNombre.Size = new Size(99, 30);
            lbNombre.TabIndex = 1;
            lbNombre.Text = "Nombre:";
            // 
            // txtfNombre
            // 
            txtfNombre.Font = new Font("Segoe UI", 14F);
            txtfNombre.Location = new Point(129, 9);
            txtfNombre.Multiline = true;
            txtfNombre.Name = "txtfNombre";
            txtfNombre.Size = new Size(164, 30);
            txtfNombre.TabIndex = 0;
            // 
            // EditarUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(306, 162);
            Controls.Add(pnl);
            Name = "EditarUsuario";
            Text = "EditarUsuario";
            Load += EditarUsuario_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Label lbApellido;
        private TextBox txtfApellido;
        private Button bCancelar;
        private Button bAceptar;
        private Label lbNombre;
        private TextBox txtfNombre;
    }
}