namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class EntreFechas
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
            lbAnyioDesp = new Label();
            txtfAnyioDesp = new TextBox();
            lbMesDesp = new Label();
            txtfMesDesp = new TextBox();
            lbDiaDesp = new Label();
            txtfDiaDesp = new TextBox();
            lbAnyioAnt = new Label();
            txtfAnyioAnt = new TextBox();
            lbFechDesp = new Label();
            lbFechAnt = new Label();
            lbMesAnt = new Label();
            txtfMesAnt = new TextBox();
            lbDiaAnt = new Label();
            txtfDiaAnt = new TextBox();
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(lbAnyioDesp);
            pnl.Controls.Add(txtfAnyioDesp);
            pnl.Controls.Add(lbMesDesp);
            pnl.Controls.Add(txtfMesDesp);
            pnl.Controls.Add(lbDiaDesp);
            pnl.Controls.Add(txtfDiaDesp);
            pnl.Controls.Add(lbAnyioAnt);
            pnl.Controls.Add(txtfAnyioAnt);
            pnl.Controls.Add(lbFechDesp);
            pnl.Controls.Add(lbFechAnt);
            pnl.Controls.Add(lbMesAnt);
            pnl.Controls.Add(txtfMesAnt);
            pnl.Controls.Add(lbDiaAnt);
            pnl.Controls.Add(txtfDiaAnt);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(417, 284);
            pnl.TabIndex = 0;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(304, 233);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 8;
            bCancelar.Text = "Cancelar";
            bCancelar.UseVisualStyleBackColor = true;
            bCancelar.Click += bCancelar_Click;
            // 
            // bAceptar
            // 
            bAceptar.Font = new Font("Segoe UI", 12F);
            bAceptar.Location = new Point(9, 233);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 7;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // lbAnyioDesp
            // 
            lbAnyioDesp.AutoSize = true;
            lbAnyioDesp.Font = new Font("Segoe UI", 16F);
            lbAnyioDesp.Location = new Point(273, 167);
            lbAnyioDesp.Name = "lbAnyioDesp";
            lbAnyioDesp.Size = new Size(57, 30);
            lbAnyioDesp.TabIndex = 41;
            lbAnyioDesp.Text = "Año:";
            // 
            // txtfAnyioDesp
            // 
            txtfAnyioDesp.Font = new Font("Segoe UI", 14F);
            txtfAnyioDesp.Location = new Point(336, 164);
            txtfAnyioDesp.Multiline = true;
            txtfAnyioDesp.Name = "txtfAnyioDesp";
            txtfAnyioDesp.Size = new Size(65, 33);
            txtfAnyioDesp.TabIndex = 6;
            txtfAnyioDesp.TextAlign = HorizontalAlignment.Center;
            txtfAnyioDesp.Leave += txtfAnyioDesp_Leave;
            // 
            // lbMesDesp
            // 
            lbMesDesp.AutoSize = true;
            lbMesDesp.Font = new Font("Segoe UI", 16F);
            lbMesDesp.Location = new Point(136, 167);
            lbMesDesp.Name = "lbMesDesp";
            lbMesDesp.Size = new Size(59, 30);
            lbMesDesp.TabIndex = 39;
            lbMesDesp.Text = "Mes:";
            // 
            // txtfMesDesp
            // 
            txtfMesDesp.Font = new Font("Segoe UI", 14F);
            txtfMesDesp.Location = new Point(201, 164);
            txtfMesDesp.Multiline = true;
            txtfMesDesp.Name = "txtfMesDesp";
            txtfMesDesp.Size = new Size(55, 33);
            txtfMesDesp.TabIndex = 5;
            txtfMesDesp.TextAlign = HorizontalAlignment.Center;
            txtfMesDesp.Leave += txtfMesDesp_Leave;
            // 
            // lbDiaDesp
            // 
            lbDiaDesp.AutoSize = true;
            lbDiaDesp.Font = new Font("Segoe UI", 16F);
            lbDiaDesp.Location = new Point(9, 167);
            lbDiaDesp.Name = "lbDiaDesp";
            lbDiaDesp.Size = new Size(49, 30);
            lbDiaDesp.TabIndex = 37;
            lbDiaDesp.Text = "Día:";
            // 
            // txtfDiaDesp
            // 
            txtfDiaDesp.Font = new Font("Segoe UI", 14F);
            txtfDiaDesp.Location = new Point(64, 164);
            txtfDiaDesp.Multiline = true;
            txtfDiaDesp.Name = "txtfDiaDesp";
            txtfDiaDesp.Size = new Size(55, 33);
            txtfDiaDesp.TabIndex = 4;
            txtfDiaDesp.TextAlign = HorizontalAlignment.Center;
            txtfDiaDesp.Leave += txtfDiaDesp_Leave;
            // 
            // lbAnyioAnt
            // 
            lbAnyioAnt.AutoSize = true;
            lbAnyioAnt.Font = new Font("Segoe UI", 16F);
            lbAnyioAnt.Location = new Point(273, 63);
            lbAnyioAnt.Name = "lbAnyioAnt";
            lbAnyioAnt.Size = new Size(57, 30);
            lbAnyioAnt.TabIndex = 35;
            lbAnyioAnt.Text = "Año:";
            // 
            // txtfAnyioAnt
            // 
            txtfAnyioAnt.Font = new Font("Segoe UI", 14F);
            txtfAnyioAnt.Location = new Point(336, 60);
            txtfAnyioAnt.Multiline = true;
            txtfAnyioAnt.Name = "txtfAnyioAnt";
            txtfAnyioAnt.Size = new Size(65, 33);
            txtfAnyioAnt.TabIndex = 3;
            txtfAnyioAnt.TextAlign = HorizontalAlignment.Center;
            txtfAnyioAnt.Leave += txtfAnyioAnt_Leave;
            // 
            // lbFechDesp
            // 
            lbFechDesp.AutoSize = true;
            lbFechDesp.Font = new Font("Segoe UI", 16F);
            lbFechDesp.Location = new Point(120, 116);
            lbFechDesp.Name = "lbFechDesp";
            lbFechDesp.Size = new Size(175, 30);
            lbFechDesp.TabIndex = 33;
            lbFechDesp.Text = "Hasta esta fecha:";
            // 
            // lbFechAnt
            // 
            lbFechAnt.AutoSize = true;
            lbFechAnt.Font = new Font("Segoe UI", 16F);
            lbFechAnt.Location = new Point(120, 9);
            lbFechAnt.Name = "lbFechAnt";
            lbFechAnt.Size = new Size(182, 30);
            lbFechAnt.TabIndex = 32;
            lbFechAnt.Text = "Desde esta fecha:";
            // 
            // lbMesAnt
            // 
            lbMesAnt.AutoSize = true;
            lbMesAnt.Font = new Font("Segoe UI", 16F);
            lbMesAnt.Location = new Point(136, 63);
            lbMesAnt.Name = "lbMesAnt";
            lbMesAnt.Size = new Size(59, 30);
            lbMesAnt.TabIndex = 31;
            lbMesAnt.Text = "Mes:";
            // 
            // txtfMesAnt
            // 
            txtfMesAnt.Font = new Font("Segoe UI", 14F);
            txtfMesAnt.Location = new Point(201, 60);
            txtfMesAnt.Multiline = true;
            txtfMesAnt.Name = "txtfMesAnt";
            txtfMesAnt.Size = new Size(55, 33);
            txtfMesAnt.TabIndex = 2;
            txtfMesAnt.TextAlign = HorizontalAlignment.Center;
            txtfMesAnt.Leave += txtfMesAnt_Leave;
            // 
            // lbDiaAnt
            // 
            lbDiaAnt.AutoSize = true;
            lbDiaAnt.Font = new Font("Segoe UI", 16F);
            lbDiaAnt.Location = new Point(9, 63);
            lbDiaAnt.Name = "lbDiaAnt";
            lbDiaAnt.Size = new Size(49, 30);
            lbDiaAnt.TabIndex = 29;
            lbDiaAnt.Text = "Día:";
            // 
            // txtfDiaAnt
            // 
            txtfDiaAnt.Font = new Font("Segoe UI", 14F);
            txtfDiaAnt.Location = new Point(64, 60);
            txtfDiaAnt.Multiline = true;
            txtfDiaAnt.Name = "txtfDiaAnt";
            txtfDiaAnt.Size = new Size(55, 33);
            txtfDiaAnt.TabIndex = 1;
            txtfDiaAnt.TextAlign = HorizontalAlignment.Center;
            txtfDiaAnt.Leave += txtfDiaAnt_Leave;
            // 
            // EntreFechas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 284);
            Controls.Add(pnl);
            Name = "EntreFechas";
            Text = "EntreFechas";
            Load += EntreFechas_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Label lbFechDesp;
        private Label lbFechAnt;
        private Label lbMesAnt;
        private TextBox txtfMesAnt;
        private Label lbDiaAnt;
        private TextBox txtfDiaAnt;
        private Label lbAnyioAnt;
        private TextBox txtfAnyioAnt;
        private Label lbAnyioDesp;
        private TextBox txtfAnyioDesp;
        private Label lbMesDesp;
        private TextBox txtfMesDesp;
        private Label lbDiaDesp;
        private TextBox txtfDiaDesp;
        private Button bCancelar;
        private Button bAceptar;
    }
}