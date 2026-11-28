using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Restaurante.Datos.Entidades;
using Restaurante.Negocio;

namespace Restaurante.Presentacion.Administracion.Productos
{
    public partial class FrmNuevoProducto : Form
    {
        private readonly ProductosServices _productosServices = new ProductosServices();
        private readonly CategoriasServicio _categoriaServices = new CategoriasServicio();
        public FrmNuevoProducto()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var producto = new Producto
            {
                Nombre = txtNombre.Text.Trim(),
                PVP = nudPVP.Value,
                Costo_Fabricacion = nudPC.Value,
                CategoriasId = (int)cmbCategoria.SelectedValue
            };

            try
            {
                if (_productosServices.insertar(producto))
                {
                    MessageBox.Show("Se guardo con exito");
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Ocurrio un error al guardar");
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrio un error al guardar");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmNuevoProducto_Load(object sender, EventArgs e)
        {
            cmbCategoria.DataSource = _categoriaServices.todos();
            cmbCategoria.ValueMember = "id";
            cmbCategoria.DisplayMember = "Detalle";
        }
    }
}
