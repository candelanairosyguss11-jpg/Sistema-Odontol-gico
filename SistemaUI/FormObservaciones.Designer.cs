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
            buttonVolver = new Button();
            buttonAgregar = new Button();
            panel1 = new Panel();
            label2 = new Label();
            dgvNuevasObservaciones = new DataGridView();
            textNuevaObservacion = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNuevasObservaciones).BeginInit();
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
            buttonVolver.Click += buttonVolver_Click;
            // 
            // buttonAgregar
            // 
            buttonAgregar.Location = new Point(542, 386);
            buttonAgregar.Name = "buttonAgregar";
            buttonAgregar.Size = new Size(201, 29);
            buttonAgregar.TabIndex = 7;
            buttonAgregar.Text = "Agregar Observación";
            buttonAgregar.UseVisualStyleBackColor = true;
            buttonAgregar.Click += buttonAgregar_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dgvNuevasObservaciones);
            panel1.Controls.Add(textNuevaObservacion);
            panel1.Location = new Point(21, 65);
            panel1.Name = "panel1";
            panel1.Size = new Size(713, 311);
            panel1.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 3);
            label2.Name = "label2";
            label2.Size = new Size(168, 20);
            label2.TabIndex = 4;
            label2.Text = "Escribir la observación : ";
            // 
            // dgvNuevasObservaciones
            // 
            dgvNuevasObservaciones.BackgroundColor = SystemColors.Control;
            dgvNuevasObservaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNuevasObservaciones.Location = new Point(0, 45);
            dgvNuevasObservaciones.Name = "dgvNuevasObservaciones";
            dgvNuevasObservaciones.RowHeadersWidth = 51;
            dgvNuevasObservaciones.Size = new Size(713, 263);
            dgvNuevasObservaciones.TabIndex = 3;
            // 
            // textNuevaObservacion
            // 
            textNuevaObservacion.Location = new Point(169, 0);
            textNuevaObservacion.Name = "textNuevaObservacion";
            textNuevaObservacion.Size = new Size(544, 27);
            textNuevaObservacion.TabIndex = 2;
            // 
            // FormObservaciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(buttonAgregar);
            Controls.Add(buttonVolver);
            Name = "FormObservaciones";
            Text = "FormObservaciones";
            Load += FormObservaciones_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNuevasObservaciones).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonVolver;
        private Button buttonAgregar;
        private Panel panel1;
        private Label label1;
        private TextBox textNuevaObservacion;
        private DataGridView dgvNuevasObservaciones;
        private Label label2;
    }
}