namespace Restaurante.Presentacion.Administracion.Roles
{
    partial class FrmListaRoles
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
            lstListaRoles = new ListBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(247, 314);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(127, 47);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(147, 314);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 47);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(47, 314);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 47);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // lstListaRoles
            // 
            lstListaRoles.FormattingEnabled = true;
            lstListaRoles.Location = new Point(47, 74);
            lstListaRoles.Name = "lstListaRoles";
            lstListaRoles.Size = new Size(411, 221);
            lstListaRoles.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(147, 39);
            label1.Name = "label1";
            label1.Size = new Size(158, 32);
            label1.TabIndex = 8;
            label1.Text = "Lista de Roles";
            // 
            // FrmListaRoles
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(517, 386);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(lstListaRoles);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmListaRoles";
            Text = "FrmListaRoles";
            Activated += FrmListaRoles_Activated;
            Load += FrmListaRoles_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEliminar;
        private Button btnEditar;
        private Button btnNuevo;
        private ListBox lstListaRoles;
        private Label label1;
    }
}