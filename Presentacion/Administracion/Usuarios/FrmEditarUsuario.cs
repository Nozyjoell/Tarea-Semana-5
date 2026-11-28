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
    public partial class FrmEditarUsuario : Form
    {
        int _id = 0;
        private readonly UsuariosServices _UsuarioServices = new UsuariosServices();
        private readonly RolesServices _rolesServices = new RolesServices();
        public FrmEditarUsuario(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var usuario = new Usuarioss
            {
                id = _id,
                usuario = txtUsuario.Text.Trim(),
                contraseña = txtContraseña.Text.Trim(),
                RolesId = Convert.ToInt32(cmbRoles.SelectedValue)
            };

            try
            {
                if (_UsuarioServices.editar(usuario))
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

        private void FrmEditarUsuario_Load(object sender, EventArgs e)
        {
            var usuario = _UsuarioServices.uno(_id);
            //txtUsuario.Text = usuario.usuario;
            //txtContraseña.Text = usuario.contraseña;

            if (usuario != null)
            {
                txtUsuario.Text = usuario.usuario;
                txtContraseña.Text = usuario.contraseña;

                // Cargar las categorías
                cmbRoles.DataSource = _rolesServices.todos();
                cmbRoles.ValueMember = "id";
                cmbRoles.DisplayMember = "Detalle";

                // Seleccionar la categoría del producto
                cmbRoles.SelectedValue = usuario.RolesId;
            }


        }
    }
}
