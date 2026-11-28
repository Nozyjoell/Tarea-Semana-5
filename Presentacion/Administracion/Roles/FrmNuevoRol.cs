using Restaurante.Datos.Entidades;
using Restaurante.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurante.Presentacion.Administracion.Roles
{
    public partial class FrmNuevoRol : Form
    {
        private readonly RolesServices _rolesServices = new RolesServices();
        public FrmNuevoRol()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            var rol = new Roless
            {
                detalle = txtDetalle.Text.Trim()
            };

            try
            {
                if (_rolesServices.insertar(rol))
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


    }
}
