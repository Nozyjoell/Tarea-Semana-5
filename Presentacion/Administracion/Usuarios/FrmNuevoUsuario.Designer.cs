namespace Restaurante.Presentacion.Administracion.Usuarios
{
    partial class FrmNuevoUsuario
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
            label2 = new Label();
            txtUsuario = new TextBox();
            label1 = new Label();
            label3 = new Label();
            txtContraseña = new TextBox();
            label5 = new Label();
            cmbRoles = new ComboBox();
            btnSalir = new Button();
            btnGuardar = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 74);
            label2.Name = "label2";
            label2.Size = new Size(94, 32);
            label2.TabIndex = 11;
            label2.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(62, 119);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(239, 39);
            txtUsuario.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(82, 22);
            label1.Name = "label1";
            label1.Size = new Size(172, 32);
            label1.TabIndex = 9;
            label1.Text = "Nuevo Usuario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(62, 179);
            label3.Name = "label3";
            label3.Size = new Size(134, 32);
            label3.TabIndex = 13;
            label3.Text = "Contraseña";
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(62, 224);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(239, 39);
            txtContraseña.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(62, 276);
            label5.Name = "label5";
            label5.Size = new Size(70, 32);
            label5.TabIndex = 15;
            label5.Text = "Roles";
            // 
            // cmbRoles
            // 
            cmbRoles.FormattingEnabled = true;
            cmbRoles.Location = new Point(62, 322);
            cmbRoles.Name = "cmbRoles";
            cmbRoles.Size = new Size(282, 39);
            cmbRoles.TabIndex = 14;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(194, 419);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(125, 47);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(62, 419);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(126, 47);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmNuevoUsuario
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 480);
            Controls.Add(btnSalir);
            Controls.Add(btnGuardar);
            Controls.Add(label5);
            Controls.Add(cmbRoles);
            Controls.Add(label3);
            Controls.Add(txtContraseña);
            Controls.Add(label2);
            Controls.Add(txtUsuario);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmNuevoUsuario";
            Text = "FrmNuevoUsuario";
            Load += FrmNuevoUsuario_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox txtUsuario;
        private Label label1;
        private Label label3;
        private TextBox txtContraseña;
        private Label label5;
        private ComboBox cmbRoles;
        private Button btnSalir;
        private Button btnGuardar;
    }
}