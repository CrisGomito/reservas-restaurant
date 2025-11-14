

using ReservasCRUD.Controllers;
using ReservasCRUD.Models;

namespace ReservasCRUD.Views
{
    public partial class frm_Mesas : Form
    {
        Mesa_Controller controller = new Mesa_Controller();
        int idSeleccionado = 0;

        public frm_Mesas()
        {
            InitializeComponent();
        }

        private void frm_Mesas_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            dgvMesas.DataSource = controller.Obtener();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNumero.Text == "" || txtCapacidad.Text == "")
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            Mesa_Model m = new Mesa_Model()
            {
                NumeroMesa = int.Parse(txtNumero.Text),
                Capacidad = int.Parse(txtCapacidad.Text)
            };

            controller.Insertar(m);
            MessageBox.Show("Mesa registrada correctamente.");

            txtNumero.Clear();
            txtCapacidad.Clear();

            CargarTabla();
        }

        private void dgvMesas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idSeleccionado = Convert.ToInt32(dgvMesas.Rows[e.RowIndex].Cells["IdMesa"].Value);
                txtNumero.Text = dgvMesas.Rows[e.RowIndex].Cells["NumeroMesa"].Value.ToString();
                txtCapacidad.Text = dgvMesas.Rows[e.RowIndex].Cells["Capacidad"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una mesa de la tabla.");
                return;
            }

            controller.Eliminar(idSeleccionado);
            MessageBox.Show("Mesa eliminada.");

            idSeleccionado = 0;
            txtNumero.Clear();
            txtCapacidad.Clear();
            CargarTabla();
        }
    }
}
