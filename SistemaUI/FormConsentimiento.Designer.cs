namespace SistemaUI
{
    partial class FormConsentimiento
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
            dgvConsentimientos = new DataGridView();
            textComentario = new TextBox();
            comboTratamientos = new ComboBox();
            buttonAdjuntar = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsentimientos).BeginInit();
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
            panel1.Controls.Add(dgvConsentimientos);
            panel1.Controls.Add(textComentario);
            panel1.Controls.Add(comboTratamientos);
            panel1.Controls.Add(buttonAdjuntar);
            panel1.Location = new Point(27, 54);
            panel1.Name = "panel1";
            panel1.Size = new Size(746, 342);
            panel1.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 6);
            label1.Name = "label1";
            label1.Size = new Size(149, 20);
            label1.TabIndex = 15;
            label1.Text = "Tipo de tratamiento :";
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
            // dgvConsentimientos
            // 
            dgvConsentimientos.AllowUserToAddRows = false;
            dgvConsentimientos.BackgroundColor = SystemColors.Control;
            dgvConsentimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsentimientos.Location = new Point(95, 84);
            dgvConsentimientos.Name = "dgvConsentimientos";
            dgvConsentimientos.ReadOnly = true;
            dgvConsentimientos.RowHeadersWidth = 51;
            dgvConsentimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConsentimientos.Size = new Size(542, 211);
            dgvConsentimientos.TabIndex = 13;
            // 
            // textComentario
            // 
            textComentario.Location = new Point(95, 51);
            textComentario.Name = "textComentario";
            textComentario.Size = new Size(125, 27);
            textComentario.TabIndex = 14;
            // 
            // comboTratamientos
            // 
            comboTratamientos.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTratamientos.FormattingEnabled = true;
            comboTratamientos.Location = new Point(155, 3);
            comboTratamientos.Name = "comboTratamientos";
            comboTratamientos.Size = new Size(151, 28);
            comboTratamientos.TabIndex = 8;
            // 
            // buttonAdjuntar
            // 
            buttonAdjuntar.Location = new Point(238, 51);
            buttonAdjuntar.Name = "buttonAdjuntar";
            buttonAdjuntar.Size = new Size(148, 29);
            buttonAdjuntar.TabIndex = 9;
            buttonAdjuntar.Text = "Adjuntar archivo";
            buttonAdjuntar.UseVisualStyleBackColor = true;
            buttonAdjuntar.Click += buttonAdjuntar_Click;
            // 
            // FormConsentimiento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(buttonVolver);
            Name = "FormConsentimiento";
            Text = "FormConsentimiento";
            Load += FormConsentimiento_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsentimientos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonVolver;
        private Panel panel1;
        private Button buttonAbrir;
        private DataGridView dgvConsentimientos;
        private TextBox textComentario;
        private ComboBox comboTratamientos;
        private Button buttonAdjuntar;
        private Label label1;
    }
}