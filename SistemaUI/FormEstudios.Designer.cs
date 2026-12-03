namespace SistemaUI
{
    partial class FormEstudios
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
            panelCentral = new Panel();
            dgvEstudios = new DataGridView();
            panelSuperior = new Panel();
            textComentario = new TextBox();
            label2 = new Label();
            label1 = new Label();
            comboTipo = new ComboBox();
            textAdjuntar = new TextBox();
            buttonAdjuntar = new Button();
            textEnlace = new TextBox();
            buttonAgregar = new Button();
            panel3 = new Panel();
            buttonAbrir = new Button();
            panelCentral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEstudios).BeginInit();
            panelSuperior.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panelCentral
            // 
            panelCentral.Controls.Add(dgvEstudios);
            panelCentral.Controls.Add(panelSuperior);
            panelCentral.Controls.Add(panel3);
            panelCentral.Dock = DockStyle.Fill;
            panelCentral.Location = new Point(0, 0);
            panelCentral.Name = "panelCentral";
            panelCentral.Size = new Size(1244, 450);
            panelCentral.TabIndex = 7;
            panelCentral.Paint += panel1_Paint;
            // 
            // dgvEstudios
            // 
            dgvEstudios.AllowUserToAddRows = false;
            dgvEstudios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEstudios.BackgroundColor = SystemColors.Control;
            dgvEstudios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstudios.Dock = DockStyle.Fill;
            dgvEstudios.Location = new Point(0, 74);
            dgvEstudios.Name = "dgvEstudios";
            dgvEstudios.ReadOnly = true;
            dgvEstudios.RowHeadersVisible = false;
            dgvEstudios.RowHeadersWidth = 51;
            dgvEstudios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudios.Size = new Size(1244, 297);
            dgvEstudios.TabIndex = 13;
            // 
            // panelSuperior
            // 
            panelSuperior.Controls.Add(textComentario);
            panelSuperior.Controls.Add(label2);
            panelSuperior.Controls.Add(label1);
            panelSuperior.Controls.Add(comboTipo);
            panelSuperior.Controls.Add(textAdjuntar);
            panelSuperior.Controls.Add(buttonAdjuntar);
            panelSuperior.Controls.Add(textEnlace);
            panelSuperior.Controls.Add(buttonAgregar);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Location = new Point(0, 0);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(1244, 74);
            panelSuperior.TabIndex = 17;
            // 
            // textComentario
            // 
            textComentario.Location = new Point(406, 8);
            textComentario.Name = "textComentario";
            textComentario.Size = new Size(332, 27);
            textComentario.TabIndex = 18;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(306, 12);
            label2.Name = "label2";
            label2.Size = new Size(94, 20);
            label2.TabIndex = 17;
            label2.Text = "Comentario :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 15);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 16;
            label1.Text = "Tipo de archivo :";
            label1.Click += label1_Click;
            // 
            // comboTipo
            // 
            comboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTipo.FormattingEnabled = true;
            comboTipo.Location = new Point(125, 12);
            comboTipo.Name = "comboTipo";
            comboTipo.Size = new Size(151, 28);
            comboTipo.TabIndex = 8;
            comboTipo.SelectedIndexChanged += comboTipo_SelectedIndexChanged;
            // 
            // textAdjuntar
            // 
            textAdjuntar.Location = new Point(785, 9);
            textAdjuntar.Name = "textAdjuntar";
            textAdjuntar.Size = new Size(297, 27);
            textAdjuntar.TabIndex = 14;
            // 
            // buttonAdjuntar
            // 
            buttonAdjuntar.Location = new Point(1088, 10);
            buttonAdjuntar.Name = "buttonAdjuntar";
            buttonAdjuntar.Size = new Size(148, 29);
            buttonAdjuntar.TabIndex = 9;
            buttonAdjuntar.Text = "Adjuntar archivo";
            buttonAdjuntar.UseVisualStyleBackColor = true;
            buttonAdjuntar.Click += buttonAdjuntar_Click;
            // 
            // textEnlace
            // 
            textEnlace.Location = new Point(785, 47);
            textEnlace.Name = "textEnlace";
            textEnlace.Size = new Size(297, 27);
            textEnlace.TabIndex = 12;
            // 
            // buttonAgregar
            // 
            buttonAgregar.Location = new Point(1088, 45);
            buttonAgregar.Name = "buttonAgregar";
            buttonAgregar.Size = new Size(148, 29);
            buttonAgregar.TabIndex = 10;
            buttonAgregar.Text = "Agregar Enlace";
            buttonAgregar.UseVisualStyleBackColor = true;
            buttonAgregar.Click += buttonAgregar_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(buttonAbrir);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 371);
            panel3.Name = "panel3";
            panel3.Size = new Size(1244, 79);
            panel3.TabIndex = 18;
            // 
            // buttonAbrir
            // 
            buttonAbrir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAbrir.Location = new Point(1088, 6);
            buttonAbrir.Name = "buttonAbrir";
            buttonAbrir.Size = new Size(144, 29);
            buttonAbrir.TabIndex = 11;
            buttonAbrir.Text = "Abrir seleccionado";
            buttonAbrir.UseVisualStyleBackColor = true;
            buttonAbrir.Click += buttonAbrir_Click;
            // 
            // FormEstudios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1244, 450);
            Controls.Add(panelCentral);
            Name = "FormEstudios";
            Text = "FormEstudios";
            Load += FormEstudios_Load;
            panelCentral.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEstudios).EndInit();
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panelCentral;
        private ComboBox comboTipo;
        private Button buttonAdjuntar;
        private Button buttonAgregar;
        private Button buttonAbrir;
        private DataGridView dgvEstudios;
        private TextBox textAdjuntar;
        private TextBox textEnlace;
        private Label label1;
        private Panel panelSuperior;
        private Panel panel3;
        private TextBox textComentario;
        private Label label2;
    }
}