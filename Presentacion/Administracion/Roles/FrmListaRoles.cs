using Restaurante.Negocio;
using Restaurante.Presentacion.Administracion.Categorias;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurante.Presentacion.Administracion.Roles
{
    public partial class FrmListaRoles : Form
    {
        public readonly RolesServices _roles = new RolesServices();
        public FrmListaRoles()
        {
            InitializeComponent();
        }

        private void FrmListaRoles_Load(object sender, EventArgs e)
        {
            cargarListas();
        }

        public void cargarListas()
        {
            lstListaRoles.DataSource = null;
            lstListaRoles.Items.Clear();
            lstListaRoles.DataSource = _roles.todos();
            lstListaRoles.ValueMember = "id";
            lstListaRoles.DisplayMember = "detalle";
        }

        private void FrmListaRoles_Activated(object sender, EventArgs e)
        {
            cargarListas();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frmNuevo = new FrmNuevoRol();
            frmNuevo.ShowDialog();
            cargarListas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lstListaRoles.SelectedIndex == -1) return;
            var frmEditar = new FrmEditarRol((int)lstListaRoles.SelectedValue);
            frmEditar.ShowDialog();
            cargarListas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult mensaje = MessageBox.Show("Eliminar Rol", "Desea eliminar el Rol",
                MessageBoxButtons.YesNo);
            if (mensaje == DialogResult.Yes)
            {
                if (_roles.eliminar((int)lstListaRoles.SelectedValue))
                {
                    MessageBox.Show("Rol", "Se leimino con exito", MessageBoxButtons.OK,
                        MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Roles", "No se elimino la categoria",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Rol", "Usuario cancelo el borrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        
    }
}
