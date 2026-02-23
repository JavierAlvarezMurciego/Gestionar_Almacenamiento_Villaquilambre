namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class CambiarContrasenya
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
            lblContra = new Label();
            txtfContra = new TextBox();
            bCancelar = new Button();
            bAceptar = new Button();
            txtfUsuario = new TextBox();
            lblNom = new Label();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(lblRepContra);
            pnl.Controls.Add(txtfRepContra);
            pnl.Controls.Add(lblContra);
            pnl.Controls.Add(txtfContra);
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(txtfUsuario);
            pnl.Controls.Add(lblNom);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(280, 336);
            pnl.TabIndex = 0;
            // 
            // lblRepContra
            // 
            lblRepContra.AutoSize = true;
            lblRepContra.Font = new Font("Segoe UI", 20F);
            lblRepContra.Location = new Point(26, 182);
            lblRepContra.Name = "lblRepContra";
            lblRepContra.Size = new Size(228, 37);
            lblRepContra.TabIndex = 34;
            lblRepContra.Text = "Repita contraseña\r\n";
            // 
            // txtfRepContra
            // 
            txtfRepContra.Font = new Font("Segoe UI", 16F);
            txtfRepContra.Location = new Point(15, 222);
            txtfRepContra.Multiline = true;
            txtfRepContra.Name = "txtfRepContra";
            txtfRepContra.PasswordChar = '*';
            txtfRepContra.Size = new Size(250, 35);
            txtfRepContra.TabIndex = 2;
            txtfRepContra.TextAlign = HorizontalAlignment.Center;
            // 
            // lblContra
            // 
            lblContra.AutoSize = true;
            lblContra.Font = new Font("Segoe UI", 20F);
            lblContra.Location = new Point(64, 87);
            lblContra.Name = "lblContra";
            lblContra.Size = new Size(151, 37);
            lblContra.TabIndex = 32;
            lblContra.Text = "Contraseña\r\n";
            // 
            // txtfContra
            // 
            txtfContra.Font = new Font("Segoe UI", 16F);
            txtfContra.Location = new Point(14, 127);
            txtfContra.Multiline = true;
            txtfContra.Name = "txtfContra";
            txtfContra.PasswordChar = '*';
            txtfContra.Size = new Size(250, 35);
            txtfContra.TabIndex = 1;
            txtfContra.TextAlign = HorizontalAlignment.Center;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(167, 286);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 4;
            bCancelar.Text = "Cancelar";
            bCancelar.UseVisualStyleBackColor = true;
            bCancelar.Click += bCancelar_Click;
            // 
            // bAceptar
            // 
            bAceptar.Font = new Font("Segoe UI", 12F);
            bAceptar.Location = new Point(15, 286);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 3;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_ClickAsync;
            // 
            // txtfUsuario
            // 
            txtfUsuario.Font = new Font("Segoe UI", 16F);
            txtfUsuario.Location = new Point(18, 49);
            txtfUsuario.Multiline = true;
            txtfUsuario.Name = "txtfUsuario";
            txtfUsuario.ReadOnly = true;
            txtfUsuario.Size = new Size(250, 35);
            txtfUsuario.TabIndex = 0;
            txtfUsuario.TextAlign = HorizontalAlignment.Center;
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 20F);
            lblNom.Location = new Point(95, 9);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(108, 37);
            lblNom.TabIndex = 7;
            lblNom.Text = "Usuario";
            // 
            // CambiarContrasenya
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(280, 336);
            Controls.Add(pnl);
            Name = "CambiarContrasenya";
            Text = "CambiarContrasenya";
            Load += CambiarContrasenya_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private TextBox txtfUsuario;
        private Label lblNom;
        private Label lblRepContra;
        private TextBox txtfRepContra;
        private Label lblContra;
        private TextBox txtfContra;
        private Button bCancelar;
        private Button bAceptar;
    }
}