namespace Restaurante.Presentacion.Administracion.Productos
{
    partial class FrmEditarProducto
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
            btnGuardar = new Button();
            btnSalir = new Button();
            label1 = new Label();
            txtNombre = new TextBox();
            nudPVP = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            nudPC = new NumericUpDown();
            label5 = new Label();
            cmbCategoria = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudPVP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPC).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(76, 474);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(126, 47);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(208, 474);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(125, 47);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 21);
            label1.Name = "label1";
            label1.Size = new Size(177, 32);
            label1.TabIndex = 5;
            label1.Text = "Editar Producto";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(52, 115);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(239, 39);
            txtNombre.TabIndex = 6;
            // 
            // nudPVP
            // 
            nudPVP.DecimalPlaces = 2;
            nudPVP.Increment = new decimal(new int[] { 10, 0, 0, 131072 });
            nudPVP.Location = new Point(52, 206);
            nudPVP.Name = "nudPVP";
            nudPVP.Size = new Size(150, 39);
            nudPVP.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 70);
            label2.Name = "label2";
            label2.Size = new Size(239, 32);
            label2.TabIndex = 8;
            label2.Text = "Nombre de Producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 161);
            label3.Name = "label3";
            label3.Size = new Size(55, 32);
            label3.TabIndex = 9;
            label3.Text = "PVP";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 259);
            label4.Name = "label4";
            label4.Size = new Size(181, 32);
            label4.TabIndex = 10;
            label4.Text = "Precio de Costo";
            // 
            // nudPC
            // 
            nudPC.DecimalPlaces = 2;
            nudPC.Increment = new decimal(new int[] { 10, 0, 0, 131072 });
            nudPC.Location = new Point(52, 309);
            nudPC.Name = "nudPC";
            nudPC.Size = new Size(150, 39);
            nudPC.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(52, 369);
            label5.Name = "label5";
            label5.Size = new Size(126, 32);
            label5.TabIndex = 15;
            label5.Text = "Categorias";
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(52, 415);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(282, 39);
            cmbCategoria.TabIndex = 14;
            // 
            // FrmEditarProducto
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 546);
            Controls.Add(label5);
            Controls.Add(cmbCategoria);
            Controls.Add(nudPC);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(nudPVP);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnGuardar);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmEditarProducto";
            Text = "FrmEditarProducto";
            Load += FrmEditarProducto_Load;
            ((System.ComponentModel.ISupportInitialize)nudPVP).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPC).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnSalir;
        private Label label1;
        private TextBox txtNombre;
        private NumericUpDown nudPVP;
        private Label label2;
        private Label label3;
        private Label label4;
        private NumericUpDown nudPC;
        private Label label5;
        private ComboBox cmbCategoria;
    }
}