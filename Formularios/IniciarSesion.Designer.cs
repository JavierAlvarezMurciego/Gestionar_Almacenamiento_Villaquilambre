namespace Gestionar_Almacen_Mejorado
{
    partial class IniciarSesion
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnl = new Panel();
            txtfNom = new TextBox();
            txtfContra = new TextBox();
            bIniciar = new Button();
            lblContra = new Label();
            lblNom = new Label();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(txtfNom);
            pnl.Controls.Add(txtfContra);
            pnl.Controls.Add(bIniciar);
            pnl.Controls.Add(lblContra);
            pnl.Controls.Add(lblNom);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(464, 243);
            pnl.TabIndex = 0;
            // 
            // txtfNom
            // 
            txtfNom.Font = new Font("Segoe UI", 16F);
            txtfNom.Location = new Point(12, 49);
            txtfNom.Multiline = true;
            txtfNom.Name = "txtfNom";
            txtfNom.Size = new Size(440, 35);
            txtfNom.TabIndex = 1;
            txtfNom.TextAlign = HorizontalAlignment.Center;
            // 
            // txtfContra
            // 
            txtfContra.Font = new Font("Segoe UI", 16F);
            txtfContra.Location = new Point(12, 127);
            txtfContra.Multiline = true;
            txtfContra.Name = "txtfContra";
            txtfContra.PasswordChar = '.';
            txtfContra.Size = new Size(440, 35);
            txtfContra.TabIndex = 2;
            txtfContra.TextAlign = HorizontalAlignment.Center;
            // 
            // bIniciar
            // 
            bIniciar.Font = new Font("Segoe UI", 16F);
            bIniciar.Location = new Point(12, 191);
            bIniciar.Name = "bIniciar";
            bIniciar.Size = new Size(440, 40);
            bIniciar.TabIndex = 3;
            bIniciar.Text = "Iniciar Sesión";
            bIniciar.UseVisualStyleBackColor = true;
            bIniciar.Click += bIniciar_Click;
            // 
            // lblContra
            // 
            lblContra.AutoSize = true;
            lblContra.Font = new Font("Segoe UI", 20F);
            lblContra.Location = new Point(166, 87);
            lblContra.Name = "lblContra";
            lblContra.Size = new Size(151, 37);
            lblContra.TabIndex = 3;
            lblContra.Text = "Contraseña\r\n";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 20F);
            lblNom.Location = new Point(123, 9);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(242, 37);
            lblNom.TabIndex = 2;
            lblNom.Text = "Nombre y Apellido";
            // 
            // IniciarSesion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(464, 243);
            Controls.Add(pnl);
            Name = "IniciarSesion";
            Text = "Usuario";
            Load += IniciarSesion_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Label lblNom;
        private Label lblContra;
        private Button bIniciar;
        private TextBox txtfContra;
        private TextBox txtfNom;
    }
}
