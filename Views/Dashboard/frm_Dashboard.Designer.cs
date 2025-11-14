namespace ReservasCRUD.Views.Dashboard
{
    partial class frm_Dashboard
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
            pnlOpciones = new Panel();
            panel1 = new Panel();
            btn_Reservaciones = new Button();
            btn_Clientes = new Button();
            btn_Mesas = new Button();
            pnlContenido = new Panel();
            label1 = new Label();
            pnlOpciones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlOpciones
            // 
            pnlOpciones.Controls.Add(panel1);
            pnlOpciones.Controls.Add(btn_Reservaciones);
            pnlOpciones.Controls.Add(btn_Clientes);
            pnlOpciones.Controls.Add(btn_Mesas);
            pnlOpciones.Location = new Point(0, 3);
            pnlOpciones.Margin = new Padding(5);
            pnlOpciones.Name = "pnlOpciones";
            pnlOpciones.Size = new Size(203, 463);
            pnlOpciones.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Location = new Point(198, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(608, 33);
            panel1.TabIndex = 2;
            // 
            // btn_Reservaciones
            // 
            btn_Reservaciones.Location = new Point(41, 222);
            btn_Reservaciones.Margin = new Padding(5);
            btn_Reservaciones.Name = "btn_Reservaciones";
            btn_Reservaciones.Size = new Size(147, 62);
            btn_Reservaciones.TabIndex = 4;
            btn_Reservaciones.Text = "Reservaciones";
            btn_Reservaciones.UseVisualStyleBackColor = true;
            // 
            // btn_Clientes
            // 
            btn_Clientes.Location = new Point(41, 135);
            btn_Clientes.Margin = new Padding(5);
            btn_Clientes.Name = "btn_Clientes";
            btn_Clientes.Size = new Size(147, 62);
            btn_Clientes.TabIndex = 3;
            btn_Clientes.Text = "Clientes";
            btn_Clientes.UseVisualStyleBackColor = true;
            // 
            // btn_Mesas
            // 
            btn_Mesas.Location = new Point(41, 50);
            btn_Mesas.Margin = new Padding(5);
            btn_Mesas.Name = "btn_Mesas";
            btn_Mesas.Size = new Size(147, 62);
            btn_Mesas.TabIndex = 2;
            btn_Mesas.Text = "Mesas";
            btn_Mesas.UseVisualStyleBackColor = true;
            // 
            // pnlContenido
            // 
            pnlContenido.Location = new Point(198, 31);
            pnlContenido.Margin = new Padding(5);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(608, 435);
            pnlContenido.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(370, 3);
            label1.Name = "label1";
            label1.Size = new Size(303, 25);
            label1.TabIndex = 0;
            label1.Text = "Sistema de Reservas - Restaurant";
            // 
            // frm_Dashboard
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(808, 465);
            Controls.Add(label1);
            Controls.Add(pnlOpciones);
            Controls.Add(pnlContenido);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "frm_Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frm_Dashboard";
            pnlOpciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlOpciones;
        private Panel pnlContenido;
        private Button btn_Reservaciones;
        private Button btn_Clientes;
        private Button btn_Mesas;
        private Label label1;
        private Panel panel1;
    }
}