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
    public partial class FrmEditarProducto : Form
    {
        int _id = 0;
        private readonly ProductosServices _productosServices = new ProductosServices();
        private readonly CategoriasServicio _caregoriasServices = new CategoriasServicio();
        public FrmEditarProducto(int id)
        {
            InitializeComponent();
            _id = id;
        }

        async private void btnGuardar_Click(object sender, EventArgs e)
        {
            var producto = new Producto
            {
                Id = _id,
                Nombre = txtNombre.Text.Trim(),
                PVP = nudPVP.Value,
                Costo_Fabricacion = nudPC.Value,
                CategoriasId = Convert.ToInt32(cmbCategoria.SelectedValue)
            };

            try
            {
                if (await _productosServices.editar(producto))
                {
                    MessageBox.Show("Se guardo con exito");
                    this.DialogResult = DialogResult.OK;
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

        private void FrmEditarProducto_Load(object sender, EventArgs e)
        {
            var producto = _productosServices.uno(_id);

            if (producto != null)
            {
                txtNombre.Text = producto.Nombre;
                nudPVP.Value = producto.PVP;
                nudPC.Value = producto.Costo_Fabricacion;

                // Cargar las categorías
                cmbCategoria.DataSource = _caregoriasServices.todos();
                cmbCategoria.ValueMember = "id";
                cmbCategoria.DisplayMember = "Detalle";

                // Seleccionar la categoría del producto
                cmbCategoria.SelectedValue = producto.CategoriasId;
            }
        }
    }
}
