

using ReservasCRUD.Controllers;
using ReservasCRUD.Models;
using System;
using System.Data;

namespace ReservasCRUD.Views
{
    public partial class frm_Reservas : Form
    {
        Reserva_Controller reservaController = new Reserva_Controller();
        Mesa_Controller mesaController = new Mesa_Controller();
        Cliente_Controller clienteController = new Cliente_Controller();

        private int idReservaSeleccionada = 0;

        public frm_Reservas()
        {
            InitializeComponent();
            CargarCombos();
            CargarTabla();
            // Evento de selección en la tabla
            dgvReservas.CellClick += dgvReservas_CellClick;
        }
        private void CargarCombos()
        {
            // Clientes
            DataTable clientes = clienteController.Obtener();
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "IdCliente";
            cmbCliente.SelectedIndex = -1;

            // Mesas
            DataTable mesas = mesaController.Obtener();
            cmbMesa.DataSource = mesas;
            cmbMesa.DisplayMember = "NumeroMesa";
            cmbMesa.ValueMember = "IdMesa";
            cmbMesa.SelectedIndex = -1;
        }

        private void CargarTabla()
        {
            dgvReservas.DataSource = reservaController.Obtener();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedIndex == -1 || cmbMesa.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un cliente y una mesa.", "Datos incompletos");
                return;
            }

            Reserva_Model r = new Reserva_Model()
            {
                IdCliente = Convert.ToInt32(cmbCliente.SelectedValue),
                IdMesa = Convert.ToInt32(cmbMesa.SelectedValue),
                FechaReserva = dtpFecha.Value
            };

            try
            {
                reservaController.Insertar(r);
                MessageBox.Show("Reserva registrada correctamente.");

                CargarTabla();

                cmbCliente.SelectedIndex = -1;
                cmbMesa.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }

        private void dgvReservas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idReservaSeleccionada = Convert.ToInt32(
                    dgvReservas.Rows[e.RowIndex].Cells["IdReserva"].Value
                );
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idReservaSeleccionada == 0)
            {
                MessageBox.Show("Seleccione una reserva de la tabla.", "Ninguna seleccionada");
                return;
            }

            var confirm = MessageBox.Show(
                "¿Seguro que desea eliminar esta reserva?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.No)
                return;

            try
            {
                reservaController.Eliminar(idReservaSeleccionada);
                MessageBox.Show("Reserva eliminada.");

                CargarTabla();
                idReservaSeleccionada = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}
