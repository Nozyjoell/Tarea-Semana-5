using Restaurante.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Restaurante.Datos.Entidades;

namespace Restaurante.Presentacion.Administracion.Categorias
{
    public partial class FrmEditarCategoria : Form
    {
        int _id = 0;
        private readonly CategoriasServicio _categoriaServices = new CategoriasServicio();
        public FrmEditarCategoria(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var categoria = new Categoriass
            {
                id = _id,
                detalle = txtDetalle.Text.Trim()
            };

            try
            {
                if (_categoriaServices.editar(categoria))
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

        private void FrmEditarCategoria_Load(object sender, EventArgs e)
        {
            var categoria = _categoriaServices.uno(_id);
            txtDetalle.Text = categoria.detalle;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
