using Restaurante.Migrations;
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
    public partial class FrmNuevaCategoria : Form
    {
        private readonly CategoriasServicio _categoriaServices = new CategoriasServicio();
        public FrmNuevaCategoria()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var categoria = new Categoriass
            {
                detalle = txtDetalle.Text.Trim()
            };

            try
            {
                if (_categoriaServices.insertar(categoria))
                {
                    MessageBox.Show("Se guardo con exito");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ocurrio un error al guardar");
                }
            }
            catch(Exception)
            {
                MessageBox.Show("Ocurrio un error al guardar");
            }

        }
    }
}
