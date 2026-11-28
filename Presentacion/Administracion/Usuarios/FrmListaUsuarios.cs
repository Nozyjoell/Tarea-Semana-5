using Restaurante.Negocio;
using Restaurante.Presentacion.Administracion.Categorias;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurante.Presentacion.Administracion.Usuarios
{
    public partial class FrmListaUsuarios : Form
    {
        public readonly UsuariosServices _usuarios = new UsuariosServices();
        public FrmListaUsuarios()
        {
            InitializeComponent();
        }

        private void FrmListaUsuarios_Load(object sender, EventArgs e)
        {
            cargarListas();
        }

        public void cargarListas()
        {
            lstListaUsuarios.DataSource = null;
            lstListaUsuarios.Items.Clear();
            lstListaUsuarios.DataSource = _usuarios.todos();
            lstListaUsuarios.ValueMember = "id";
            lstListaUsuarios.DisplayMember = "usuario";
        }

        private void FrmListaUsuarios_Activated(object sender, EventArgs e)
        {
            cargarListas();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frmNuevo = new FrmNuevoUsuario();
            frmNuevo.ShowDialog();
            cargarListas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lstListaUsuarios.SelectedIndex == -1) return;
            var frmEditar = new FrmEditarUsuario((int)lstListaUsuarios.SelectedValue);
            frmEditar.ShowDialog();
            cargarListas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult mensaje = MessageBox.Show("Eliminar usuario", "Desea eliminar el usuario",
                MessageBoxButtons.YesNo);
            if (mensaje == DialogResult.Yes)
            {
                if (_usuarios.eliminar((int)lstListaUsuarios.SelectedValue))
                {
                    MessageBox.Show("Usuario", "Se leimino con exito", MessageBoxButtons.OK,
                        MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Usuarios", "No se elimino el usuario",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Usuario", "Se a cancelo el borrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        
    }
}
