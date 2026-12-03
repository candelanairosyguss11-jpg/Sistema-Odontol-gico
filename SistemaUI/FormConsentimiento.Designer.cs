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
            panelCentral = new Panel();
            dgvConsentimientos = new DataGridView();
            panelInferior = new FlowLayoutPanel();
            buttonAbrir = new Button();
            label1 = new Label();
            comboTratamientos = new ComboBox();
            panelSuperior = new Panel();
            buttonAdjuntar = new Button();
            textComentario = new TextBox();
            panelCentral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsentimientos).BeginInit();
            panelInferior.SuspendLayout();
            panelSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // panelCentral
            // 
            panelCentral.Anchor = AnchorStyles.None;
            panelCentral.Controls.Add(dgvConsentimientos);
            panelCentral.Controls.Add(panelInferior);
            panelCentral.Controls.Add(label1);
            panelCentral.Controls.Add(comboTratamientos);
            panelCentral.Controls.Add(panelSuperior);
            panelCentral.Location = new Point(81, 72);
            panelCentral.Name = "panelCentral";
            panelCentral.Size = new Size(937, 450);
            panelCentral.TabIndex = 8;
            // 
            // dgvConsentimientos
            // 
            dgvConsentimientos.AllowUserToAddRows = false;
            dgvConsentimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConsentimientos.BackgroundColor = SystemColors.Control;
            dgvConsentimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsentimientos.Dock = DockStyle.Fill;
            dgvConsentimientos.Location = new Point(0, 75);
            dgvConsentimientos.Name = "dgvConsentimientos";
            dgvConsentimientos.ReadOnly = true;
            dgvConsentimientos.RowHeadersVisible = false;
            dgvConsentimientos.RowHeadersWidth = 51;
            dgvConsentimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConsentimientos.Size = new Size(937, 303);
            dgvConsentimientos.TabIndex = 13;
            // 
            // panelInferior
            // 
            panelInferior.Controls.Add(buttonAbrir);
            panelInferior.Dock = DockStyle.Bottom;
            panelInferior.FlowDirection = FlowDirection.RightToLeft;
            panelInferior.Location = new Point(0, 378);
            panelInferior.Name = "panelInferior";
            panelInferior.Size = new Size(937, 72);
            panelInferior.TabIndex = 17;
            // 
            // buttonAbrir
            // 
            buttonAbrir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAbrir.Location = new Point(790, 3);
            buttonAbrir.Name = "buttonAbrir";
            buttonAbrir.Size = new Size(144, 29);
            buttonAbrir.TabIndex = 11;
            buttonAbrir.Text = "Abrir seleccionado";
            buttonAbrir.UseVisualStyleBackColor = true;
            buttonAbrir.Click += buttonAbrir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(149, 20);
            label1.TabIndex = 15;
            label1.Text = "Tipo de tratamiento :";
            // 
            // comboTratamientos
            // 
            comboTratamientos.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTratamientos.FormattingEnabled = true;
            comboTratamientos.Location = new Point(167, 12);
            comboTratamientos.Name = "comboTratamientos";
            comboTratamientos.Size = new Size(151, 28);
            comboTratamientos.TabIndex = 8;
            // 
            // panelSuperior
            // 
            panelSuperior.Controls.Add(buttonAdjuntar);
            panelSuperior.Controls.Add(textComentario);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Location = new Point(0, 0);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(937, 75);
            panelSuperior.TabIndex = 16;
            // 
            // buttonAdjuntar
            // 
            buttonAdjuntar.Location = new Point(640, 11);
            buttonAdjuntar.Name = "buttonAdjuntar";
            buttonAdjuntar.Size = new Size(148, 29);
            buttonAdjuntar.TabIndex = 9;
            buttonAdjuntar.Text = "Adjuntar archivo";
            buttonAdjuntar.UseVisualStyleBackColor = true;
            buttonAdjuntar.Click += buttonAdjuntar_Click;
            // 
            // textComentario
            // 
            textComentario.Location = new Point(414, 12);
            textComentario.Name = "textComentario";
            textComentario.PlaceholderText = "Agregar comentario";
            textComentario.Size = new Size(220, 27);
            textComentario.TabIndex = 14;
            // 
            // FormConsentimiento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1083, 594);
            Controls.Add(panelCentral);
            Name = "FormConsentimiento";
            Text = "FormConsentimiento";
            Load += FormConsentimiento_Load;
            panelCentral.ResumeLayout(false);
            panelCentral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsentimientos).EndInit();
            panelInferior.ResumeLayout(false);
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelCentral;
        private Button buttonAbrir;
        private DataGridView dgvConsentimientos;
        private TextBox textComentario;
        private ComboBox comboTratamientos;
        private Button buttonAdjuntar;
        private Label label1;
        private Panel panelSuperior;
        private FlowLayoutPanel panelInferior;
    }
}