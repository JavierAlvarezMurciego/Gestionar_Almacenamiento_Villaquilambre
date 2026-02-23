namespace Gestionar_Almacen_Mejorado.Formularios
{
    partial class AnyadirDatos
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
            components = new System.ComponentModel.Container();
            pnl = new Panel();
            cbTipUni = new ComboBox();
            txtNumSerie = new TextBox();
            lbNumSerie = new Label();
            lbSubCategoria = new Label();
            lbCategoria = new Label();
            cbSubcategoria = new ComboBox();
            cbCategoria = new ComboBox();
            bCancelar = new Button();
            bAceptar = new Button();
            txtfDescripcionNew = new TextBox();
            lbTipUni = new Label();
            txtfControlStockNew = new TextBox();
            lbControlStock = new Label();
            lbDescripcion = new Label();
            txtfNomNew = new TextBox();
            lbNom = new Label();
            ctMenu = new ContextMenuStrip(components);
            pnl.SuspendLayout();
            SuspendLayout();
            // 
            // pnl
            // 
            pnl.Controls.Add(cbTipUni);
            pnl.Controls.Add(txtNumSerie);
            pnl.Controls.Add(lbNumSerie);
            pnl.Controls.Add(lbSubCategoria);
            pnl.Controls.Add(lbCategoria);
            pnl.Controls.Add(cbSubcategoria);
            pnl.Controls.Add(cbCategoria);
            pnl.Controls.Add(bCancelar);
            pnl.Controls.Add(bAceptar);
            pnl.Controls.Add(txtfDescripcionNew);
            pnl.Controls.Add(lbTipUni);
            pnl.Controls.Add(txtfControlStockNew);
            pnl.Controls.Add(lbControlStock);
            pnl.Controls.Add(lbDescripcion);
            pnl.Controls.Add(txtfNomNew);
            pnl.Controls.Add(lbNom);
            pnl.Dock = DockStyle.Fill;
            pnl.Location = new Point(0, 0);
            pnl.Name = "pnl";
            pnl.Size = new Size(385, 481);
            pnl.TabIndex = 0;
            // 
            // cbTipUni
            // 
            cbTipUni.Font = new Font("Segoe UI", 14F);
            cbTipUni.FormattingEnabled = true;
            cbTipUni.Location = new Point(205, 376);
            cbTipUni.Name = "cbTipUni";
            cbTipUni.Size = new Size(164, 33);
            cbTipUni.TabIndex = 7;
            cbTipUni.SelectedIndexChanged += cbTipUni_SelectedIndexChanged;
            cbTipUni.TextUpdate += cbTipUni_TextUpdate;
            cbTipUni.Leave += cbTipUni_Leave;
            cbTipUni.MouseDown += cbTipUni_MouseDown;
            // 
            // txtNumSerie
            // 
            txtNumSerie.Font = new Font("Segoe UI", 14F);
            txtNumSerie.Location = new Point(205, 269);
            txtNumSerie.Multiline = true;
            txtNumSerie.Name = "txtNumSerie";
            txtNumSerie.Size = new Size(164, 33);
            txtNumSerie.TabIndex = 5;
            txtNumSerie.KeyDown += txtNumSerie_KeyDown;
            // 
            // lbNumSerie
            // 
            lbNumSerie.AutoSize = true;
            lbNumSerie.Font = new Font("Segoe UI", 16F);
            lbNumSerie.Location = new Point(12, 272);
            lbNumSerie.Name = "lbNumSerie";
            lbNumSerie.Size = new Size(184, 30);
            lbNumSerie.TabIndex = 23;
            lbNumSerie.Text = "Numero de Serie:";
            // 
            // lbSubCategoria
            // 
            lbSubCategoria.AutoSize = true;
            lbSubCategoria.Font = new Font("Segoe UI", 16F);
            lbSubCategoria.Location = new Point(12, 68);
            lbSubCategoria.Name = "lbSubCategoria";
            lbSubCategoria.Size = new Size(145, 30);
            lbSubCategoria.TabIndex = 22;
            lbSubCategoria.Text = "Subcategoría:";
            // 
            // lbCategoria
            // 
            lbCategoria.AutoSize = true;
            lbCategoria.Font = new Font("Segoe UI", 16F);
            lbCategoria.Location = new Point(12, 12);
            lbCategoria.Name = "lbCategoria";
            lbCategoria.Size = new Size(112, 30);
            lbCategoria.TabIndex = 21;
            lbCategoria.Text = "Categoría:";
            // 
            // cbSubcategoria
            // 
            cbSubcategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSubcategoria.Font = new Font("Segoe UI", 14F);
            cbSubcategoria.FormattingEnabled = true;
            cbSubcategoria.Location = new Point(205, 65);
            cbSubcategoria.Name = "cbSubcategoria";
            cbSubcategoria.Size = new Size(164, 33);
            cbSubcategoria.TabIndex = 2;
            cbSubcategoria.SelectedIndexChanged += cbSubCategoria_SelectedIndexChanged;
            // 
            // cbCategoria
            // 
            cbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategoria.Font = new Font("Segoe UI", 14F);
            cbCategoria.FormattingEnabled = true;
            cbCategoria.Location = new Point(205, 9);
            cbCategoria.Name = "cbCategoria";
            cbCategoria.Size = new Size(164, 33);
            cbCategoria.TabIndex = 1;
            cbCategoria.SelectedIndexChanged += cbCategoria_SelectedIndexChanged;
            // 
            // bCancelar
            // 
            bCancelar.Font = new Font("Segoe UI", 12F);
            bCancelar.Location = new Point(268, 427);
            bCancelar.Name = "bCancelar";
            bCancelar.Size = new Size(101, 39);
            bCancelar.TabIndex = 9;
            bCancelar.Text = "Cancelar";
            bCancelar.UseVisualStyleBackColor = true;
            bCancelar.Click += bCancelar_Click;
            // 
            // bAceptar
            // 
            bAceptar.Font = new Font("Segoe UI", 12F);
            bAceptar.Location = new Point(12, 427);
            bAceptar.Name = "bAceptar";
            bAceptar.Size = new Size(101, 39);
            bAceptar.TabIndex = 8;
            bAceptar.Text = "Aceptar";
            bAceptar.UseVisualStyleBackColor = true;
            bAceptar.Click += bAceptar_Click;
            // 
            // txtfDescripcionNew
            // 
            txtfDescripcionNew.Font = new Font("Segoe UI", 14F);
            txtfDescripcionNew.Location = new Point(205, 180);
            txtfDescripcionNew.Multiline = true;
            txtfDescripcionNew.Name = "txtfDescripcionNew";
            txtfDescripcionNew.Size = new Size(164, 67);
            txtfDescripcionNew.TabIndex = 4;
            txtfDescripcionNew.KeyDown += txtfDescripcionNew_KeyDown;
            // 
            // lbTipUni
            // 
            lbTipUni.AutoSize = true;
            lbTipUni.Font = new Font("Segoe UI", 16F);
            lbTipUni.Location = new Point(12, 379);
            lbTipUni.Name = "lbTipUni";
            lbTipUni.Size = new Size(194, 30);
            lbTipUni.TabIndex = 14;
            lbTipUni.Text = "Tipos de unidades:";
            // 
            // txtfControlStockNew
            // 
            txtfControlStockNew.Font = new Font("Segoe UI", 14F);
            txtfControlStockNew.Location = new Point(205, 322);
            txtfControlStockNew.Multiline = true;
            txtfControlStockNew.Name = "txtfControlStockNew";
            txtfControlStockNew.Size = new Size(164, 33);
            txtfControlStockNew.TabIndex = 6;
            txtfControlStockNew.KeyDown += txtfControlStockNew_KeyDown;
            txtfControlStockNew.Leave += txtfControlStockNew_Leave;
            // 
            // lbControlStock
            // 
            lbControlStock.AutoSize = true;
            lbControlStock.Font = new Font("Segoe UI", 16F);
            lbControlStock.Location = new Point(12, 325);
            lbControlStock.Name = "lbControlStock";
            lbControlStock.Size = new Size(148, 30);
            lbControlStock.TabIndex = 12;
            lbControlStock.Text = "Control Stock:";
            // 
            // lbDescripcion
            // 
            lbDescripcion.AutoSize = true;
            lbDescripcion.Font = new Font("Segoe UI", 16F);
            lbDescripcion.Location = new Point(12, 179);
            lbDescripcion.Name = "lbDescripcion";
            lbDescripcion.Size = new Size(130, 30);
            lbDescripcion.TabIndex = 11;
            lbDescripcion.Text = "Descripción:";
            // 
            // txtfNomNew
            // 
            txtfNomNew.Font = new Font("Segoe UI", 14F);
            txtfNomNew.Location = new Point(205, 122);
            txtfNomNew.Multiline = true;
            txtfNomNew.Name = "txtfNomNew";
            txtfNomNew.Size = new Size(164, 33);
            txtfNomNew.TabIndex = 3;
            txtfNomNew.KeyDown += txtfNomNew_KeyDown;
            txtfNomNew.Leave += txtfNomNew_Leave;
            // 
            // lbNom
            // 
            lbNom.AutoSize = true;
            lbNom.Font = new Font("Segoe UI", 16F);
            lbNom.Location = new Point(12, 125);
            lbNom.Name = "lbNom";
            lbNom.Size = new Size(99, 30);
            lbNom.TabIndex = 1;
            lbNom.Text = "Nombre:";
            // 
            // ctMenu
            // 
            ctMenu.Name = "contextMenuStrip1";
            ctMenu.Size = new Size(61, 4);
            ctMenu.Click += ctMenu_Click;
            // 
            // AnyadirDatos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(385, 481);
            Controls.Add(pnl);
            Name = "AnyadirDatos";
            Text = "Añadir Datos";
            Load += AnyadirDatos_Load;
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl;
        private Label lbNom;
        private TextBox txtfNomNew;
        private Button bCancelar;
        private Button bAceptar;
        private TextBox txtfDescripcionNew;
        private Label lbTipUni;
        private TextBox txtfControlStockNew;
        private Label lbControlStock;
        private Label lbDescripcion;
        private ComboBox cbSubcategoria;
        private ComboBox cbCategoria;
        private Label lbSubCategoria;
        private Label lbCategoria;
        private TextBox txtNumSerie;
        private Label lbNumSerie;
        private ContextMenuStrip ctMenu;
        private ComboBox cbTipUni;
    }
}