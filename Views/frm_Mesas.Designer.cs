namespace ReservasCRUD.Views
{
    partial class frm_Mesas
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
            lblNumero = new Label();
            lblCapacidad = new Label();
            txtNumero = new TextBox();
            txtCapacidad = new TextBox();
            btnGuardar = new Button();
            btnEliminar = new Button();
            dgvMesas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMesas).BeginInit();
            SuspendLayout();
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(30, 30);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(85, 15);
            lblNumero.TabIndex = 0;
            lblNumero.Text = "Número Mesa:";
            // 
            // lblCapacidad
            // 
            lblCapacidad.AutoSize = true;
            lblCapacidad.Location = new Point(30, 70);
            lblCapacidad.Name = "lblCapacidad";
            lblCapacidad.Size = new Size(66, 15);
            lblCapacidad.TabIndex = 1;
            lblCapacidad.Text = "Capacidad:";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(165, 30);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(150, 23);
            txtNumero.TabIndex = 2;
            // 
            // txtCapacidad
            // 
            txtCapacidad.Location = new Point(165, 70);
            txtCapacidad.Name = "txtCapacidad";
            txtCapacidad.Size = new Size(150, 23);
            txtCapacidad.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.LightGreen;
            btnGuardar.Location = new Point(345, 28);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(95, 30);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.LightCoral;
            btnEliminar.Location = new Point(345, 68);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(95, 30);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvMesas
            // 
            dgvMesas.AllowUserToAddRows = false;
            dgvMesas.AllowUserToDeleteRows = false;
            dgvMesas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMesas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMesas.Location = new Point(30, 120);
            dgvMesas.MultiSelect = false;
            dgvMesas.Name = "dgvMesas";
            dgvMesas.ReadOnly = true;
            dgvMesas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMesas.Size = new Size(524, 275);
            dgvMesas.TabIndex = 6;
            dgvMesas.CellClick += dgvMesas_CellClick;
            // 
            // frm_Mesas
            // 
            ClientSize = new Size(588, 430);
            Controls.Add(dgvMesas);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(txtCapacidad);
            Controls.Add(txtNumero);
            Controls.Add(lblCapacidad);
            Controls.Add(lblNumero);
            Name = "frm_Mesas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Mesas";
            Load += frm_Mesas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMesas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Label lblNumero;
        private Label lblCapacidad;
        private TextBox txtNumero;
        private TextBox txtCapacidad;
        private Button btnGuardar;
        private Button btnEliminar;
        private DataGridView dgvMesas;
    }
}