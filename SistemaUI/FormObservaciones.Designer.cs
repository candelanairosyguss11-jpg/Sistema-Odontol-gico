namespace SistemaUI
{
    partial class FormObservaciones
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
            buttonAgregar = new Button();
            panelCentral = new Panel();
            dgvNuevasObservaciones = new DataGridView();
            label2 = new Label();
            textNuevaObservacion = new TextBox();
            panelSuperior = new Panel();
            panelCentral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNuevasObservaciones).BeginInit();
            panelSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // buttonAgregar
            // 
            buttonAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAgregar.Location = new Point(969, 97);
            buttonAgregar.Name = "buttonAgregar";
            buttonAgregar.Size = new Size(201, 29);
            buttonAgregar.TabIndex = 7;
            buttonAgregar.Text = "Agregar Observación";
            buttonAgregar.UseVisualStyleBackColor = true;
            buttonAgregar.Click += buttonAgregar_Click;
            // 
            // panelCentral
            // 
            panelCentral.Controls.Add(dgvNuevasObservaciones);
            panelCentral.Controls.Add(panelSuperior);
            panelCentral.Location = new Point(81, 72);
            panelCentral.Name = "panelCentral";
            panelCentral.Size = new Size(1020, 450);
            panelCentral.TabIndex = 8;
            // 
            // dgvNuevasObservaciones
            // 
            dgvNuevasObservaciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNuevasObservaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNuevasObservaciones.BackgroundColor = SystemColors.Control;
            dgvNuevasObservaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNuevasObservaciones.Location = new Point(0, 132);
            dgvNuevasObservaciones.Name = "dgvNuevasObservaciones";
            dgvNuevasObservaciones.RowHeadersVisible = false;
            dgvNuevasObservaciones.RowHeadersWidth = 51;
            dgvNuevasObservaciones.Size = new Size(1020, 315);
            dgvNuevasObservaciones.TabIndex = 3;
            dgvNuevasObservaciones.CellContentClick += dgvNuevasObservaciones_CellContentClick;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(168, 15);
            label2.Name = "label2";
            label2.Size = new Size(152, 20);
            label2.TabIndex = 4;
            label2.Text = "Escribir observación : ";
            label2.Click += label2_Click;
            // 
            // textNuevaObservacion
            // 
            textNuevaObservacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textNuevaObservacion.Location = new Point(326, 12);
            textNuevaObservacion.Multiline = true;
            textNuevaObservacion.Name = "textNuevaObservacion";
            textNuevaObservacion.Size = new Size(840, 79);
            textNuevaObservacion.TabIndex = 2;
            // 
            // panelSuperior
            // 
            panelSuperior.Anchor = AnchorStyles.Top;
            panelSuperior.Controls.Add(buttonAgregar);
            panelSuperior.Controls.Add(textNuevaObservacion);
            panelSuperior.Controls.Add(label2);
            panelSuperior.Location = new Point(-165, 0);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(1224, 137);
            panelSuperior.TabIndex = 5;
            // 
            // FormObservaciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1561, 664);
            Controls.Add(panelCentral);
            Name = "FormObservaciones";
            Text = "FormObservaciones";
            Load += FormObservaciones_Load;
            panelCentral.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNuevasObservaciones).EndInit();
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button buttonAgregar;
        private Panel panelCentral;
        private Label label1;
        private DataGridView dgvNuevasObservaciones;
        private Label label2;
        private Panel panelSuperior;
        private TextBox textNuevaObservacion;
    }
}