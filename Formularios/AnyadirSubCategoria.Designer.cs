namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class AnyadirSubCategoria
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
            lbCategoria = new Label();
            cbCategoria = new ComboBox();
            bCancelar = new Button();
            bAceptar = new Button();
            lbSubCategoria = new Label();
            txtfSubCategoria = new TextBox();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(lbCategoria);
            pnl.Controls.Add(cbCategoria);
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(lbSubCategoria);
            pnl.Controls.Add(txtfSubCategoria);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(340, 165);
            pnl.TabIndex = 3;
            // 
            // lbCategoria
            // 
            lbCategoria.AutoSize = true;
            lbCategoria.Font = new Font("Segoe UI", 16F);
            lbCategoria.Location = new Point(12, 12);
            lbCategoria.Name = "lbCategoria";
            lbCategoria.Size = new Size(112, 30);
            lbCategoria.TabIndex = 23;
            lbCategoria.Text = "Categoría:";
            // 
            // cbCategoria
            // 
            cbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategoria.Font = new Font("Segoe UI", 14F);
            cbCategoria.FormattingEnabled = true;
            cbCategoria.Location = new Point(163, 9);
            cbCategoria.Name = "cbCategoria";
            cbCategoria.Size = new Size(164, 33);
            cbCategoria.TabIndex = 0;
            cbCategoria.SelectedIndexChanged += cbCategoria_SelectedIndexChanged;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(227, 114);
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
            bAceptar.Location = new Point(12, 114);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 2;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // lbSubCategoria
            // 
            lbSubCategoria.AutoSize = true;
            lbSubCategoria.Font = new Font("Segoe UI", 16F);
            lbSubCategoria.Location = new Point(12, 61);
            lbSubCategoria.Name = "lbSubCategoria";
            lbSubCategoria.Size = new Size(145, 30);
            lbSubCategoria.TabIndex = 1;
            lbSubCategoria.Text = "Subcategoría:";
            // 
            // txtfSubCategoria
            // 
            txtfSubCategoria.Font = new Font("Segoe UI", 14F);
            txtfSubCategoria.Location = new Point(163, 61);
            txtfSubCategoria.Multiline = true;
            txtfSubCategoria.Name = "txtfSubCategoria";
            txtfSubCategoria.Size = new Size(164, 30);
            txtfSubCategoria.TabIndex = 1;
            txtfSubCategoria.Leave += txtfSubCategoria_Leave;
            // 
            // AnyadirSubCategoria
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 165);
            Controls.Add(pnl);
            Name = "AnyadirSubCategoria";
            Text = "Añadir Subcategoría";
            Load += AnyadirSubCategoria_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Button bCancelar;
        private Button bAceptar;
        private Label lbSubCategoria;
        private TextBox txtfSubCategoria;
        private Label lbCategoria;
        private ComboBox cbCategoria;
    }
}