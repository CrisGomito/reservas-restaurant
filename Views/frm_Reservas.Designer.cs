namespace ReservasCRUD.Views
{
    partial class frm_Reservas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCliente = new Label();
            lblMesa = new Label();
            lblFecha = new Label();
            cmbCliente = new ComboBox();
            cmbMesa = new ComboBox();
            dtpFecha = new DateTimePicker();
            btnGuardar = new Button();
            btnEliminar = new Button();
            dgvReservas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(30, 25);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(75, 25);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // lblMesa
            // 
            lblMesa.AutoSize = true;
            lblMesa.Location = new Point(30, 65);
            lblMesa.Name = "lblMesa";
            lblMesa.Size = new Size(61, 25);
            lblMesa.TabIndex = 1;
            lblMesa.Text = "Mesa:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(30, 105);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(65, 25);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(100, 22);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(200, 33);
            cmbCliente.TabIndex = 3;
            // 
            // cmbMesa
            // 
            cmbMesa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMesa.FormattingEnabled = true;
            cmbMesa.Location = new Point(100, 62);
            cmbMesa.Name = "cmbMesa";
            cmbMesa.Size = new Size(200, 33);
            cmbMesa.TabIndex = 4;
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(100, 102);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 32);
            dtpFecha.TabIndex = 5;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.LightGreen;
            btnGuardar.Location = new Point(330, 22);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(95, 30);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.LightCoral;
            btnEliminar.Location = new Point(330, 62);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(95, 30);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvReservas
            // 
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Location = new Point(30, 150);
            dgvReservas.MultiSelect = false;
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(541, 238);
            dgvReservas.TabIndex = 8;
            // 
            // frm_Reservas
            // 
            ClientSize = new Size(620, 420);
            Controls.Add(dgvReservas);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(dtpFecha);
            Controls.Add(cmbMesa);
            Controls.Add(cmbCliente);
            Controls.Add(lblFecha);
            Controls.Add(lblMesa);
            Controls.Add(lblCliente);
            Font = new Font("Segoe UI", 14F);
            Name = "frm_Reservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Reservas";
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblMesa;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.ComboBox cmbMesa;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dgvReservas;
    }
}