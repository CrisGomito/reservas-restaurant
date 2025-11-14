

using ReservasCRUD.Controllers;
using ReservasCRUD.Models;

namespace ReservasCRUD.Views
{
    public partial class frm_Clientes : Form
    {
        Cliente_Controller controller = new Cliente_Controller();
        int idSeleccionado = 0;

        public frm_Clientes()
        {
            InitializeComponent();
        }

        private void frm_Clientes_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            dgvClientes.DataSource = controller.Obtener();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtTelefono.Text == "")
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            Cliente_Model c = new Cliente_Model()
            {
                Nombre = txtNombre.Text,
                Telefono = txtTelefono.Text
            };

            controller.Insertar(c);
            MessageBox.Show("Cliente registrado correctamente.");

            txtNombre.Clear();
            txtTelefono.Clear();

            CargarTabla();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idSeleccionado = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["IdCliente"].Value);
                txtNombre.Text = dgvClientes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtTelefono.Text = dgvClientes.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente de la tabla.");
                return;
            }

            controller.Eliminar(idSeleccionado);
            MessageBox.Show("Cliente eliminado.");

            idSeleccionado = 0;
            txtNombre.Clear();
            txtTelefono.Clear();
            CargarTabla();
        }
    }
}
