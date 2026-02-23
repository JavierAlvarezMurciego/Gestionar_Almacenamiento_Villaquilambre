namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class EditarSubCategoria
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
            bCancelar = new Button();
            bAceptar = new Button();
            lbCategoria = new Label();
            txtfSubCategoria = new TextBox();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(lbCategoria);
            pnl.Controls.Add(txtfSubCategoria);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(340, 107);
            pnl.TabIndex = 4;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(226, 56);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 20;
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
            bAceptar.TabIndex = 19;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // lbCategoria
            // 
            lbCategoria.AutoSize = true;
            lbCategoria.Font = new Font("Segoe UI", 16F);
            lbCategoria.Location = new Point(12, 9);
            lbCategoria.Name = "lbCategoria";
            lbCategoria.Size = new Size(145, 30);
            lbCategoria.TabIndex = 1;
            lbCategoria.Text = "Subcategoría:";
            // 
            // txtfSubCategoria
            // 
            txtfSubCategoria.Font = new Font("Segoe UI", 16F);
            txtfSubCategoria.Location = new Point(163, 9);
            txtfSubCategoria.Multiline = true;
            txtfSubCategoria.Name = "txtfSubCategoria";
            txtfSubCategoria.Size = new Size(164, 30);
            txtfSubCategoria.TabIndex = 0;
            txtfSubCategoria.Leave += txtfSubCategoria_Leave;
            // 
            // EditarSubCategoria
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 107);
            Controls.Add(pnl);
            Name = "EditarSubCategoria";
            Text = "Editar Subcategoría";
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Button bCancelar;
        private Button bAceptar;
        private Label lbCategoria;
        private TextBox txtfSubCategoria;
    }
}