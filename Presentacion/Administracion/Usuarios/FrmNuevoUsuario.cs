using Restaurante.Datos.Entidades;
using Restaurante.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurante.Presentacion.Administracion.Usuarios
{
    public partial class FrmNuevoUsuario : Form
    {
        private readonly UsuariosServices _usuariosServices = new UsuariosServices();
        private readonly RolesServices _rolesServices = new RolesServices();
        public FrmNuevoUsuario()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var usuario = new Usuarioss
            {
                usuario = txtUsuario.Text.Trim(),
                contraseña = txtContraseña.Text.Trim(),
                RolesId = (int)cmbRoles.SelectedValue

            };

            try
            {
                if (_usuariosServices.insertar(usuario))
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

        private void FrmNuevoUsuario_Load(object sender, EventArgs e)
        {
            cmbRoles.DataSource = _rolesServices.todos();
            cmbRoles.ValueMember = "id";
            cmbRoles.DisplayMember = "Detalle";
        }
    }
}
