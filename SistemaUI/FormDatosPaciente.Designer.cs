namespace SistemaUI
{
    partial class FormDatosPaciente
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            textNombre = new TextBox();
            textApellido = new TextBox();
            label12 = new Label();
            textDNI = new TextBox();
            textTelefono = new TextBox();
            textCorreo = new TextBox();
            textNumAfiliado = new TextBox();
            textAntecedentes = new TextBox();
            textAlergias = new TextBox();
            textMedicacion = new TextBox();
            textMotivo = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            comboObraSocial = new ComboBox();
            buttonDescartar = new Button();
            buttonGuardar = new Button();
            tablaDatos = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            tablaDatos.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(43, 20);
            label1.Name = "label1";
            label1.Size = new Size(194, 40);
            label1.TabIndex = 0;
            label1.Text = "Nombre :";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(43, 140);
            label2.Name = "label2";
            label2.Size = new Size(194, 40);
            label2.TabIndex = 1;
            label2.Text = "Teléfono :";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(43, 180);
            label3.Name = "label3";
            label3.Size = new Size(194, 40);
            label3.TabIndex = 2;
            label3.Text = "Correo :";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(43, 220);
            label4.Name = "label4";
            label4.Size = new Size(194, 40);
            label4.TabIndex = 3;
            label4.Text = "Fecha de Nacimiento :";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(43, 260);
            label5.Name = "label5";
            label5.Size = new Size(194, 40);
            label5.TabIndex = 4;
            label5.Text = "Obra Social :";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Location = new Point(43, 100);
            label6.Name = "label6";
            label6.Size = new Size(194, 40);
            label6.TabIndex = 5;
            label6.Text = "DNI :";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Location = new Point(43, 300);
            label7.Name = "label7";
            label7.Size = new Size(194, 40);
            label7.TabIndex = 6;
            label7.Text = "Num. de Afiliado :";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Location = new Point(43, 363);
            label8.Name = "label8";
            label8.Size = new Size(194, 23);
            label8.TabIndex = 7;
            label8.Text = "Alergias :";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Location = new Point(43, 340);
            label9.Name = "label9";
            label9.Size = new Size(194, 23);
            label9.TabIndex = 8;
            label9.Text = "Antecedentes :";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Fill;
            label10.Location = new Point(43, 409);
            label10.Name = "label10";
            label10.Size = new Size(194, 23);
            label10.TabIndex = 9;
            label10.Text = "Motivos de Consulta :";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Location = new Point(43, 386);
            label11.Name = "label11";
            label11.Size = new Size(194, 23);
            label11.TabIndex = 10;
            label11.Text = "Medicación :";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            label11.Click += label11_Click;
            // 
            // textNombre
            // 
            textNombre.Location = new Point(243, 23);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(514, 27);
            textNombre.TabIndex = 11;
            textNombre.TextChanged += textBox1_TextChanged;
            // 
            // textApellido
            // 
            textApellido.Location = new Point(243, 63);
            textApellido.Name = "textApellido";
            textApellido.Size = new Size(514, 27);
            textApellido.TabIndex = 12;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Fill;
            label12.Location = new Point(43, 60);
            label12.Name = "label12";
            label12.Size = new Size(194, 40);
            label12.TabIndex = 13;
            label12.Text = "Apellido :";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            label12.Click += label12_Click;
            // 
            // textDNI
            // 
            textDNI.Location = new Point(243, 103);
            textDNI.Name = "textDNI";
            textDNI.Size = new Size(514, 27);
            textDNI.TabIndex = 14;
            // 
            // textTelefono
            // 
            textTelefono.Location = new Point(243, 143);
            textTelefono.Name = "textTelefono";
            textTelefono.Size = new Size(514, 27);
            textTelefono.TabIndex = 15;
            // 
            // textCorreo
            // 
            textCorreo.Location = new Point(243, 183);
            textCorreo.Name = "textCorreo";
            textCorreo.Size = new Size(514, 27);
            textCorreo.TabIndex = 16;
            // 
            // textNumAfiliado
            // 
            textNumAfiliado.Dock = DockStyle.Fill;
            textNumAfiliado.Location = new Point(243, 303);
            textNumAfiliado.Name = "textNumAfiliado";
            textNumAfiliado.Size = new Size(514, 27);
            textNumAfiliado.TabIndex = 17;
            // 
            // textAntecedentes
            // 
            textAntecedentes.Dock = DockStyle.Fill;
            textAntecedentes.Location = new Point(243, 343);
            textAntecedentes.Multiline = true;
            textAntecedentes.Name = "textAntecedentes";
            textAntecedentes.Size = new Size(514, 17);
            textAntecedentes.TabIndex = 18;
            // 
            // textAlergias
            // 
            textAlergias.Dock = DockStyle.Fill;
            textAlergias.Location = new Point(243, 366);
            textAlergias.Multiline = true;
            textAlergias.Name = "textAlergias";
            textAlergias.Size = new Size(514, 17);
            textAlergias.TabIndex = 19;
            // 
            // textMedicacion
            // 
            textMedicacion.Dock = DockStyle.Fill;
            textMedicacion.Location = new Point(243, 389);
            textMedicacion.Multiline = true;
            textMedicacion.Name = "textMedicacion";
            textMedicacion.Size = new Size(514, 17);
            textMedicacion.TabIndex = 20;
            // 
            // textMotivo
            // 
            textMotivo.Dock = DockStyle.Fill;
            textMotivo.Location = new Point(243, 412);
            textMotivo.Multiline = true;
            textMotivo.Name = "textMotivo";
            textMotivo.Size = new Size(514, 17);
            textMotivo.TabIndex = 21;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(243, 223);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(119, 27);
            dtpFechaNacimiento.TabIndex = 22;
            // 
            // comboObraSocial
            // 
            comboObraSocial.DropDownStyle = ComboBoxStyle.DropDownList;
            comboObraSocial.FormattingEnabled = true;
            comboObraSocial.Location = new Point(243, 263);
            comboObraSocial.Name = "comboObraSocial";
            comboObraSocial.Size = new Size(200, 28);
            comboObraSocial.TabIndex = 23;
            comboObraSocial.SelectedIndexChanged += comboObraSocial_SelectedIndexChanged;
            // 
            // buttonDescartar
            // 
            buttonDescartar.Anchor = AnchorStyles.None;
            buttonDescartar.Location = new Point(451, 3);
            buttonDescartar.Name = "buttonDescartar";
            buttonDescartar.Size = new Size(173, 29);
            buttonDescartar.TabIndex = 24;
            buttonDescartar.Text = "Descartar cambios";
            buttonDescartar.UseVisualStyleBackColor = true;
            buttonDescartar.Click += buttonDescartar_Click;
            // 
            // buttonGuardar
            // 
            buttonGuardar.Anchor = AnchorStyles.Right;
            buttonGuardar.Location = new Point(630, 3);
            buttonGuardar.Name = "buttonGuardar";
            buttonGuardar.Size = new Size(167, 29);
            buttonGuardar.TabIndex = 25;
            buttonGuardar.Text = "Guardar cambios";
            buttonGuardar.UseVisualStyleBackColor = true;
            buttonGuardar.Click += buttonGuardar_Click;
            // 
            // tablaDatos
            // 
            tablaDatos.ColumnCount = 2;
            tablaDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tablaDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaDatos.Controls.Add(textNombre, 1, 0);
            tablaDatos.Controls.Add(comboObraSocial, 1, 6);
            tablaDatos.Controls.Add(textApellido, 1, 1);
            tablaDatos.Controls.Add(label3, 0, 4);
            tablaDatos.Controls.Add(label4, 0, 5);
            tablaDatos.Controls.Add(label5, 0, 6);
            tablaDatos.Controls.Add(label7, 0, 7);
            tablaDatos.Controls.Add(label9, 0, 8);
            tablaDatos.Controls.Add(label11, 0, 10);
            tablaDatos.Controls.Add(label8, 0, 9);
            tablaDatos.Controls.Add(label12, 0, 1);
            tablaDatos.Controls.Add(label10, 0, 11);
            tablaDatos.Controls.Add(textDNI, 1, 2);
            tablaDatos.Controls.Add(dtpFechaNacimiento, 1, 5);
            tablaDatos.Controls.Add(textTelefono, 1, 3);
            tablaDatos.Controls.Add(label6, 0, 2);
            tablaDatos.Controls.Add(textCorreo, 1, 4);
            tablaDatos.Controls.Add(textMotivo, 1, 11);
            tablaDatos.Controls.Add(label2, 0, 3);
            tablaDatos.Controls.Add(label1, 0, 0);
            tablaDatos.Controls.Add(textMedicacion, 1, 10);
            tablaDatos.Controls.Add(textAlergias, 1, 9);
            tablaDatos.Controls.Add(textAntecedentes, 1, 8);
            tablaDatos.Controls.Add(textNumAfiliado, 1, 7);
            tablaDatos.Dock = DockStyle.Fill;
            tablaDatos.Location = new Point(0, 0);
            tablaDatos.Name = "tablaDatos";
            tablaDatos.Padding = new Padding(40, 20, 40, 20);
            tablaDatos.RowCount = 13;
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tablaDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tablaDatos.Size = new Size(800, 507);
            tablaDatos.TabIndex = 26;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(buttonGuardar);
            flowLayoutPanel1.Controls.Add(buttonDescartar);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(0, 444);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(800, 63);
            flowLayoutPanel1.TabIndex = 27;
            // 
            // FormDatosPaciente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 507);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(tablaDatos);
            Name = "FormDatosPaciente";
            Text = "Datos del Paciente";
            Load += FormDatosPaciente_Load;
            tablaDatos.ResumeLayout(false);
            tablaDatos.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox textNombre;
        private TextBox textApellido;
        private Label label12;
        private TextBox textDNI;
        private TextBox textTelefono;
        private TextBox textCorreo;
        private TextBox textNumAfiliado;
        private TextBox textAntecedentes;
        private TextBox textAlergias;
        private TextBox textMedicacion;
        private TextBox textMotivo;
        private DateTimePicker dtpFechaNacimiento;
        private ComboBox comboObraSocial;
        private Button buttonDescartar;
        private Button buttonGuardar;
        private TableLayoutPanel tablaDatos;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}