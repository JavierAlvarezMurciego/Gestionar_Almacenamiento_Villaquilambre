namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class AnyadirCategoria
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
            txtfCategoria = new TextBox();
            lbCategoria = new Label();
            pnl = new Panel();
            bCancelar = new Button();
            bAceptar = new Button();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // txtfCategoria
            // 
            txtfCategoria.Font = new Font("Segoe UI", 14F);
            txtfCategoria.Location = new Point(129, 9);
            txtfCategoria.Multiline = true;
            txtfCategoria.Name = "txtfCategoria";
            txtfCategoria.Size = new Size(164, 30);
            txtfCategoria.TabIndex = 0;
            txtfCategoria.Leave += txtfCategoria_Leave;
            // 
            // lbCategoria
            // 
            lbCategoria.AutoSize = true;
            lbCategoria.Font = new Font("Segoe UI", 16F);
            lbCategoria.Location = new Point(12, 9);
            lbCategoria.Name = "lbCategoria";
            lbCategoria.Size = new Size(112, 30);
            lbCategoria.TabIndex = 1;
            lbCategoria.Text = "Categoría:";
            // 
            // pnl
            // 
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(lbCategoria);
            pnl.Controls.Add(txtfCategoria);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(306, 107);
            pnl.TabIndex = 2;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(192, 56);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 2;
            bCancelar.Text = "Cancelar";
            bCancelar.UseVisualStyleBackColor = true;
            bCancelar.Click += bCancelar_Click;
            // 
            // bAceptar
            // 
            bAceptar.Font = new Font("Segoe UI", 12F);
            bAceptar.Location = new Point(12, 56);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 1;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // AnyadirCategoria
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(306, 107);
            Controls.Add(pnl);
            Name = "AnyadirCategoria";
            Text = "Añadir Categoría";
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtfCategoria;
        private Label lbCategoria;
        private Panel pnl;
        private Button bCancelar;
        private Button bAceptar;
    }
}