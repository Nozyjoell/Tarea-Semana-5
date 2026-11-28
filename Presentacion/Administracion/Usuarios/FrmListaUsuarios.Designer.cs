namespace Restaurante.Presentacion.Administracion.Usuarios
{
    partial class FrmListaUsuarios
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
            btnEliminar = new Button();
            btnEditar = new Button();
            btnNuevo = new Button();
            lstListaUsuarios = new ListBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(248, 298);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(127, 47);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(148, 298);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 47);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(48, 298);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 47);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // lstListaUsuarios
            // 
            lstListaUsuarios.FormattingEnabled = true;
            lstListaUsuarios.Location = new Point(48, 58);
            lstListaUsuarios.Name = "lstListaUsuarios";
            lstListaUsuarios.Size = new Size(411, 221);
            lstListaUsuarios.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(148, 23);
            label1.Name = "label1";
            label1.Size = new Size(192, 32);
            label1.TabIndex = 8;
            label1.Text = "Lista de Usuarios";
            // 
            // FrmListaUsuarios
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 391);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(lstListaUsuarios);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmListaUsuarios";
            Text = "FrmListaUsuarios";
            Activated += FrmListaUsuarios_Activated;
            Load += FrmListaUsuarios_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEliminar;
        private Button btnEditar;
        private Button btnNuevo;
        private ListBox lstListaUsuarios;
        private Label label1;
    }
}