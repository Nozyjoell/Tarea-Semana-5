using Restaurante.Presentacion.Administracion.Categorias;
using Restaurante.Presentacion.Administracion.Productos;
using Restaurante.Presentacion.Administracion.Roles;
using Restaurante.Presentacion.Administracion.Usuarios;

namespace Restaurante
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frmProductos = new FrmListaProductos();
            frmProductos.ShowDialog();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var frmCategorias = new FrmListaCategorias();
            frmCategorias.ShowDialog();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var frmUsuarios = new FrmListaUsuarios();
            frmUsuarios.ShowDialog();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var frmRoles = new FrmListaRoles();
            frmRoles.ShowDialog();
            this.Hide();
        }
    }
}
