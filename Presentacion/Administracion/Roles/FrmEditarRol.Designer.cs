namespace Restaurante.Presentacion.Administracion.Roles
{
    partial class FrmEditarRol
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
            txtDetalle = new TextBox();
            label1 = new Label();
            btnSalir = new Button();
            btnGuardar = new Button();
            SuspendLayout();
            // 
            // txtDetalle
            // 
            txtDetalle.Location = new Point(49, 87);
            txtDetalle.Name = "txtDetalle";
            txtDetalle.Size = new Size(256, 39);
            txtDetalle.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(108, 33);
            label1.Name = "label1";
            label1.Size = new Size(125, 32);
            label1.TabIndex = 11;
            label1.Text = "Nuevo Rol";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(180, 144);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(125, 47);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(48, 144);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(126, 47);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmEditarRol
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 249);
            Controls.Add(txtDetalle);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnGuardar);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmEditarRol";
            Text = "FrmEditarRol";
            Load += FrmEditarRol_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDetalle;
        private Label label1;
        private Button btnSalir;
        private Button btnGuardar;
    }
}