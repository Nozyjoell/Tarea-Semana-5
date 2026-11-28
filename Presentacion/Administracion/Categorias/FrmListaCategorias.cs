using Restaurante.Datos.Entidades;
using Restaurante.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurante.Presentacion.Administracion.Categorias
{
    public partial class FrmListaCategorias : Form
    {
        public readonly CategoriasServicio _categorias = new CategoriasServicio();
        public FrmListaCategorias()
        {
            InitializeComponent();
        }

        private void FrmListaCategorias_Load(object sender, EventArgs e)
        {
            cargarListas();
        }

        public void cargarListas()
        {
            lstListaCategorias.DataSource = null;
            lstListaCategorias.Items.Clear();
            lstListaCategorias.DataSource = _categorias.todos();
            lstListaCategorias.ValueMember = "id";
            lstListaCategorias.DisplayMember = "detalle";
        }

        private void FrmListaCategorias_Activated(object sender, EventArgs e)
        {
            cargarListas();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frmNuevo = new FrmNuevaCategoria();
            frmNuevo.ShowDialog();
            cargarListas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lstListaCategorias.SelectedIndex == -1) return;
            var frmEditar = new FrmEditarCategoria((int)lstListaCategorias.SelectedValue);
            frmEditar.ShowDialog();
            cargarListas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult mensaje = MessageBox.Show("Eliminar Categoria", "Desea eliminar la categoria",
                MessageBoxButtons.YesNo);
            if (mensaje == DialogResult.Yes)
            {
                if (_categorias.eliminar((int)lstListaCategorias.SelectedValue))
                {
                    MessageBox.Show("Categoria", "Se leimino con exito", MessageBoxButtons.OK,
                        MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Categorias", "No se elimino la categoria",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Categoria", "Usuario cancelo el borrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
