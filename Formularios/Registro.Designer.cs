namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class Registro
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
            lblRepContra = new Label();
            txtfRepContra = new TextBox();
            lblApellido = new Label();
            lblContra = new Label();
            lblNom = new Label();
            txtfContra = new TextBox();
            bCancelar = new Button();
            bAceptar = new Button();
            txtfApellido = new TextBox();
            txtfNom = new TextBox();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(lblRepContra);
            pnl.Controls.Add(txtfRepContra);
            pnl.Controls.Add(lblApellido);
            pnl.Controls.Add(lblContra);
            pnl.Controls.Add(lblNom);
            pnl.Controls.Add(txtfContra);
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(txtfApellido);
            pnl.Controls.Add(txtfNom);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(280, 446);
            pnl.TabIndex = 0;
            // 
            // lblRepContra
            // 
            lblRepContra.AutoSize = true;
            lblRepContra.Font = new Font("Segoe UI", 20F);
            lblRepContra.Location = new Point(24, 291);
            lblRepContra.Name = "lblRepContra";
            lblRepContra.Size = new Size(228, 37);
            lblRepContra.TabIndex = 28;
            lblRepContra.Text = "Repita contraseña\r\n";
            // 
            // txtfRepContra
            // 
            txtfRepContra.Font = new Font("Segoe UI", 16F);
            txtfRepContra.Location = new Point(13, 331);
            txtfRepContra.Multiline = true;
            txtfRepContra.Name = "txtfRepContra";
            txtfRepContra.PasswordChar = '*';
            txtfRepContra.Size = new Size(250, 35);
            txtfRepContra.TabIndex = 4;
            txtfRepContra.TextAlign = HorizontalAlignment.Center;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 20F);
            lblApellido.Location = new Point(37, 102);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(201, 37);
            lblApellido.TabIndex = 26;
            lblApellido.Text = "Primer Apellido";
            // 
            // lblContra
            // 
            lblContra.AutoSize = true;
            lblContra.Font = new Font("Segoe UI", 20F);
            lblContra.Location = new Point(62, 196);
            lblContra.Name = "lblContra";
            lblContra.Size = new Size(151, 37);
            lblContra.TabIndex = 25;
            lblContra.Text = "Contraseña\r\n";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 20F);
            lblNom.Location = new Point(78, 9);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(115, 37);
            lblNom.TabIndex = 24;
            lblNom.Text = "Nombre";
            // 
            // txtfContra
            // 
            txtfContra.Font = new Font("Segoe UI", 16F);
            txtfContra.Location = new Point(12, 236);
            txtfContra.Multiline = true;
            txtfContra.Name = "txtfContra";
            txtfContra.PasswordChar = '*';
            txtfContra.Size = new Size(250, 35);
            txtfContra.TabIndex = 3;
            txtfContra.TextAlign = HorizontalAlignment.Center;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(164, 395);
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
            bAceptar.Location = new Point(13, 395);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 5;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // txtfApellido
            // 
            txtfApellido.Font = new Font("Segoe UI", 16F);
            txtfApellido.Location = new Point(12, 142);
            txtfApellido.Multiline = true;
            txtfApellido.Name = "txtfApellido";
            txtfApellido.Size = new Size(250, 35);
            txtfApellido.TabIndex = 2;
            txtfApellido.TextAlign = HorizontalAlignment.Center;
            // 
            // txtfNom
            // 
            txtfNom.Font = new Font("Segoe UI", 16F);
            txtfNom.Location = new Point(12, 49);
            txtfNom.Multiline = true;
            txtfNom.Name = "txtfNom";
            txtfNom.Size = new Size(250, 35);
            txtfNom.TabIndex = 1;
            txtfNom.TextAlign = HorizontalAlignment.Center;
            // 
            // Registro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(280, 446);
            Controls.Add(pnl);
            Name = "Registro";
            Text = "Registrarse";
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private TextBox txtfNom;
        private TextBox txtfApellido;
        private TextBox txtfContra;
        private Button bCancelar;
        private Button bAceptar;
        private Label lblNom;
        private Label lblApellido;
        private Label lblContra;
        private Label lblRepContra;
        private TextBox txtfRepContra;
    }
}