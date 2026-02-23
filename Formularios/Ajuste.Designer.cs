namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class Ajuste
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
            bCambiarContra = new Button();
            bCambiarUsuario = new Button();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.BackColor = Color.AliceBlue;
            pnl.Controls.Add(bCambiarUsuario);
            pnl.Controls.Add(bCambiarContra);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(343, 187);
            pnl.TabIndex = 0;
            // 
            // bCambiarContra
            // 
            bCambiarContra.Font = new Font("Segoe UI", 16F);
            bCambiarContra.Location = new Point(12, 25);
            bCambiarContra.Name = "bCambiarContra";
            bCambiarContra.Size = new Size(312, 37);
            bCambiarContra.TabIndex = 0;
            bCambiarContra.Text = "Cambiar Contraseña";
            bCambiarContra.UseVisualStyleBackColor = true;
            bCambiarContra.Click += bCambiarContra_Click;
            // 
            // bCambiarUsuario
            // 
            bCambiarUsuario.Font = new Font("Segoe UI", 16F);
            bCambiarUsuario.Location = new Point(15, 75);
            bCambiarUsuario.Name = "bCambiarUsuario";
            bCambiarUsuario.Size = new Size(312, 37);
            bCambiarUsuario.TabIndex = 1;
            bCambiarUsuario.Text = "Cambiar de Usuario";
            bCambiarUsuario.UseVisualStyleBackColor = true;
            bCambiarUsuario.Click += bCambiarUsuario_Click;
            // 
            // Ajuste
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(343, 187);
            Controls.Add(pnl);
            Name = "Ajuste";
            Text = "Ajuste";
            pnl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Button bCambiarContra;
        private Button bCambiarUsuario;
    }
}