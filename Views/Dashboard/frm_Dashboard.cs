
namespace ReservasCRUD.Views.Dashboard
{
    public partial class frm_Dashboard : Form
    {
        public frm_Dashboard()
        {
            InitializeComponent();
            AsignarEventos();

            AbrirFormulario(new frm_Mesas());
        }

        private void AsignarEventos()
        {
            btn_Mesas.Click += Btn_Mesas_Click;
            btn_Clientes.Click += Btn_Clientes_Click;
            btn_Reservaciones.Click += Btn_Reservaciones_Click;
        }

        private void Btn_Mesas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frm_Mesas());
        }

        private void Btn_Clientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frm_Clientes());
        }

        private void Btn_Reservaciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frm_Reservas());
        }

        private void AbrirFormulario(Form formHijo)
        {
            if (this.pnlContenido.Controls.Count > 0)
            {
                var formActual = pnlContenido.Controls[0] as Form;
                if (formActual != null)
                {
                    formActual.Close();
                    formActual.Dispose();
                }
                pnlContenido.Controls.Clear();
            }

            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;

            // Agregar al panel
            this.pnlContenido.Controls.Add(formHijo);
            this.pnlContenido.Tag = formHijo;

            formHijo.Show();
        }
    }
}
