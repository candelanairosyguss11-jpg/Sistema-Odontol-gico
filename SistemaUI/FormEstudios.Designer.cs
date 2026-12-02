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
            buttonVolver = new Button();
            panel1 = new Panel();
            label1 = new Label();
            buttonAbrir = new Button();
            dgvEstudios = new DataGridView();
            textComentario = new TextBox();
            textEnlace = new TextBox();
            buttonAgregar = new Button();
            comboTipo = new ComboBox();
            buttonAdjuntar = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEstudios).BeginInit();
            SuspendLayout();
            // 
            // buttonVolver
            // 
            buttonVolver.Location = new Point(12, 12);
            buttonVolver.Name = "buttonVolver";
            buttonVolver.Size = new Size(136, 36);
            buttonVolver.TabIndex = 6;
            buttonVolver.Text = "← Volver";
            buttonVolver.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(buttonAbrir);
            panel1.Controls.Add(dgvEstudios);
            panel1.Controls.Add(textComentario);
            panel1.Controls.Add(textEnlace);
            panel1.Controls.Add(buttonAgregar);
            panel1.Controls.Add(comboTipo);
            panel1.Controls.Add(buttonAdjuntar);
            panel1.Location = new Point(28, 76);
            panel1.Name = "panel1";
            panel1.Size = new Size(746, 342);
            panel1.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 3);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 16;
            label1.Text = "Tipo de archivo :";
            // 
            // buttonAbrir
            // 
            buttonAbrir.Location = new Point(589, 310);
            buttonAbrir.Name = "buttonAbrir";
            buttonAbrir.Size = new Size(144, 29);
            buttonAbrir.TabIndex = 11;
            buttonAbrir.Text = "Abrir seleccionado";
            buttonAbrir.UseVisualStyleBackColor = true;
            buttonAbrir.Click += buttonAbrir_Click;
            // 
            // dgvEstudios
            // 
            dgvEstudios.AllowUserToAddRows = false;
            dgvEstudios.BackgroundColor = SystemColors.Control;
            dgvEstudios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstudios.Location = new Point(167, 116);
            dgvEstudios.Name = "dgvEstudios";
            dgvEstudios.ReadOnly = true;
            dgvEstudios.RowHeadersWidth = 51;
            dgvEstudios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudios.Size = new Size(542, 188);
            dgvEstudios.TabIndex = 13;
            // 
            // textComentario
            // 
            textComentario.Location = new Point(312, 37);
            textComentario.Name = "textComentario";
            textComentario.Size = new Size(125, 27);
            textComentario.TabIndex = 14;
            // 
            // textEnlace
            // 
            textEnlace.Location = new Point(312, 73);
            textEnlace.Name = "textEnlace";
            textEnlace.Size = new Size(125, 27);
            textEnlace.TabIndex = 12;
            // 
            // buttonAgregar
            // 
            buttonAgregar.Location = new Point(457, 73);
            buttonAgregar.Name = "buttonAgregar";
            buttonAgregar.Size = new Size(148, 29);
            buttonAgregar.TabIndex = 10;
            buttonAgregar.Text = "Agregar Enlace";
            buttonAgregar.UseVisualStyleBackColor = true;
            buttonAgregar.Click += buttonAgregar_Click;
            // 
            // comboTipo
            // 
            comboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTipo.FormattingEnabled = true;
            comboTipo.Location = new Point(128, 0);
            comboTipo.Name = "comboTipo";
            comboTipo.Size = new Size(151, 28);
            comboTipo.TabIndex = 8;
            // 
            // buttonAdjuntar
            // 
            buttonAdjuntar.Location = new Point(457, 35);
            buttonAdjuntar.Name = "buttonAdjuntar";
            buttonAdjuntar.Size = new Size(148, 29);
            buttonAdjuntar.TabIndex = 9;
            buttonAdjuntar.Text = "Adjuntar archivo";
            buttonAdjuntar.UseVisualStyleBackColor = true;
            buttonAdjuntar.Click += buttonAdjuntar_Click;
            // 
            // FormEstudios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(buttonVolver);
            Name = "FormEstudios";
            Text = "FormEstudios";
            Load += FormEstudios_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEstudios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonVolver;
        private Panel panel1;
        private ComboBox comboTipo;
        private Button buttonAdjuntar;
        private Button buttonAgregar;
        private Button buttonAbrir;
        private DataGridView dgvEstudios;
        private TextBox textComentario;
        private TextBox textEnlace;
        private Label label1;
    }
}