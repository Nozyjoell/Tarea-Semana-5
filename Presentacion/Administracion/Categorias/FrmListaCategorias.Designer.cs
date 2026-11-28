namespace Restaurante.Presentacion.Administracion.Categorias
{
    partial class FrmListaCategorias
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
            label1 = new Label();
            lstListaCategorias = new ListBox();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnNuevo = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(149, 30);
            label1.Name = "label1";
            label1.Size = new Size(214, 32);
            label1.TabIndex = 0;
            label1.Text = "Lista de Categorias";
            // 
            // lstListaCategorias
            // 
            lstListaCategorias.FormattingEnabled = true;
            lstListaCategorias.Location = new Point(49, 65);
            lstListaCategorias.Name = "lstListaCategorias";
            lstListaCategorias.Size = new Size(411, 221);
            lstListaCategorias.TabIndex = 1;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(249, 305);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(127, 47);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(149, 305);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 47);
            btnEditar.TabIndex = 6;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(49, 305);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 47);
            btnNuevo.TabIndex = 5;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // FrmListaCategorias
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(516, 371);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(lstListaCategorias);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmListaCategorias";
            Text = "FrmListaCategorias";
            Activated += FrmListaCategorias_Activated;
            Load += FrmListaCategorias_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lstListaCategorias;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnNuevo;
    }
}