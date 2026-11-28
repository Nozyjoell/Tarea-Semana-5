namespace Restaurante.Presentacion.Administracion.Categorias
{
    partial class FrmNuevaCategoria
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
            btnSalir = new Button();
            btnGuardar = new Button();
            label1 = new Label();
            txtDetalle = new TextBox();
            SuspendLayout();
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(201, 153);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(125, 47);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(69, 153);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(126, 47);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 39);
            label1.Name = "label1";
            label1.Size = new Size(192, 32);
            label1.TabIndex = 7;
            label1.Text = "Nueva Categoria";
            // 
            // txtDetalle
            // 
            txtDetalle.Location = new Point(70, 96);
            txtDetalle.Name = "txtDetalle";
            txtDetalle.Size = new Size(256, 39);
            txtDetalle.TabIndex = 8;
            // 
            // FrmNuevaCategoria
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 236);
            Controls.Add(txtDetalle);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnGuardar);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmNuevaCategoria";
            Text = "FrmNuevaCategoria";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSalir;
        private Button btnGuardar;
        private Label label1;
        private TextBox txtDetalle;
    }
}