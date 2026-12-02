namespace SistemaUI
{
    partial class FormListaPacientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ListadePacientes = new Label();
            textBuscarPaciente = new TextBox();
            dataGridViewPacientes = new DataGridView();
            button1 = new Button();
            panelMenu = new Panel();
            panelContenido = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPacientes).BeginInit();
            panelMenu.SuspendLayout();
            panelContenido.SuspendLayout();
            SuspendLayout();
            // 
            // ListadePacientes
            // 
            ListadePacientes.AutoSize = true;
            ListadePacientes.Font = new Font("Segoe UI", 20F);
            ListadePacientes.Location = new Point(12, 6);
            ListadePacientes.Name = "ListadePacientes";
            ListadePacientes.Size = new Size(283, 46);
            ListadePacientes.TabIndex = 0;
            ListadePacientes.Text = "Lista de Pacientes";
            // 
            // textBuscarPaciente
            // 
            textBuscarPaciente.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBuscarPaciente.Location = new Point(560, 16);
            textBuscarPaciente.Name = "textBuscarPaciente";
            textBuscarPaciente.PlaceholderText = "🔍︎ Buscar por nombre, apellido o DNI";
            textBuscarPaciente.Size = new Size(304, 27);
            textBuscarPaciente.TabIndex = 1;
            textBuscarPaciente.TextChanged += textBuscarPaciente_TextChanged;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(880, 14);
            button1.Name = "button1";
            button1.Size = new Size(190, 32);
            button1.TabIndex = 3;
            button1.Text = "Abrir historia clínica";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridViewPacientes
            // 
            dataGridViewPacientes.BackgroundColor = SystemColors.GradientInactiveCaption;
            dataGridViewPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPacientes.Dock = DockStyle.Fill;
            dataGridViewPacientes.Location = new Point(0, 0);
            dataGridViewPacientes.Name = "dataGridViewPacientes";
            dataGridViewPacientes.RowHeadersWidth = 51;
            dataGridViewPacientes.Size = new Size(1100, 540);
            dataGridViewPacientes.TabIndex = 2;
            dataGridViewPacientes.CellDoubleClick += dataGridViewPacientes_CellDoubleClick;
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(ListadePacientes);
            panelMenu.Controls.Add(button1);
            panelMenu.Controls.Add(textBuscarPaciente);
            panelMenu.Dock = DockStyle.Top;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(1100, 60);
            panelMenu.TabIndex = 4;
            // 
            // panelContenido
            // 
            panelContenido.Controls.Add(dataGridViewPacientes);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(0, 60);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(1100, 540);
            panelContenido.TabIndex = 5;
            panelContenido.Paint += panelContenido_Paint_2;
            // 
            // FormListaPacientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1100, 600);
            Controls.Add(panelContenido);
            Controls.Add(panelMenu);
            Name = "FormListaPacientes";
            Text = "FormListaPaciente";
            Load += FormListaPaciente_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewPacientes).EndInit();
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelContenido.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label ListadePacientes;
        private TextBox textBuscarPaciente;
        private DataGridView dataGridViewPacientes;
        private Button button1;
        private Panel panelMenu;
        private Panel panelContenido;
    }
}