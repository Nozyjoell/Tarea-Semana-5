using Restaurante.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Restaurante.Datos.Entidades;
using Restaurante.Migrations;

namespace Restaurante.Presentacion.Administracion.Productos
{
    public partial class FrmListaProductos : Form
    {
        private readonly ProductosServices _productos = new ProductosServices();
        public FrmListaProductos()
        {
            InitializeComponent();

        }

        private void FrmListaProductos_Load(object sender, EventArgs e)
        {
            cargarLista();
        }

        public void cargarLista()
        {
            lstListaProductos.DataSource = null;
            lstListaProductos.Items.Clear();
            lstListaProductos.DataSource = new BindingList<Producto>(_productos.todos());
            lstListaProductos.ValueMember = "id";
            lstListaProductos.DisplayMember = "nombre";
            lstListaProductos.Refresh();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frmNuevo = new FrmNuevoProducto();
            frmNuevo.ShowDialog();
            cargarLista();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lstListaProductos.SelectedIndex == -1) return;
            var frmeditar = new FrmEditarProducto((int)lstListaProductos.SelectedValue);
            frmeditar.ShowDialog();
            cargarLista();
        }

        private void FrmListaProductos_Activated(object sender, EventArgs e)
        {
            cargarLista();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult mensaje = MessageBox.Show("Eliminar Producto", "Desea eliminar el producto",
                MessageBoxButtons.YesNo);
            if (mensaje == DialogResult.Yes)
            {
                if (_productos.eliminar((int)lstListaProductos.SelectedValue))
                {
                    MessageBox.Show("Productos", "Se leimino con exito", MessageBoxButtons.OK,
                        MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Productos", "No se elimino el producto",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Productos", "Usuario cancelo el borrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        
    }
}
