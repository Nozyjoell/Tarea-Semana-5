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
    public partial class FrmEditarRol : Form
    {
        int _id = 0;
        private readonly RolesServices _rolesServices = new RolesServices();
        public FrmEditarRol(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var rol = new Roless
            {
                id = _id,
                detalle = txtDetalle.Text.Trim()
            };

            try
            {
                if (_rolesServices.editar(rol))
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

        private void FrmEditarRol_Load(object sender, EventArgs e)
        {
            var rol = _rolesServices.uno(_id);
            txtDetalle.Text = rol.detalle;
        }
    }
}
