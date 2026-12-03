namespace SistemaUI
{
    partial class FormCancelarTurno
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
            panelCancelar = new Panel();
            lblPacienteInfo = new Label();
            dgvTurnos = new DataGridView();
            buttonCancelar = new Button();
            textDNI = new TextBox();
            buttonBuscarDNI = new Button();
            panelCancelar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            SuspendLayout();
            // 
            // panelCancelar
            // 
            panelCancelar.Anchor = AnchorStyles.None;
            panelCancelar.Controls.Add(lblPacienteInfo);
            panelCancelar.Controls.Add(dgvTurnos);
            panelCancelar.Controls.Add(buttonCancelar);
            panelCancelar.Controls.Add(textDNI);
            panelCancelar.Controls.Add(buttonBuscarDNI);
            panelCancelar.Location = new Point(12, 27);
            panelCancelar.Name = "panelCancelar";
            panelCancelar.Size = new Size(1172, 688);
            panelCancelar.TabIndex = 7;
            // 
            // lblPacienteInfo
            // 
            lblPacienteInfo.AutoSize = true;
            lblPacienteInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPacienteInfo.Location = new Point(427, 57);
            lblPacienteInfo.Name = "lblPacienteInfo";
            lblPacienteInfo.Size = new Size(0, 23);
            lblPacienteInfo.TabIndex = 14;
            // 
            // dgvTurnos
            // 
            dgvTurnos.AllowUserToAddRows = false;
            dgvTurnos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTurnos.BackgroundColor = Color.White;
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Location = new Point(156, 102);
            dgvTurnos.MultiSelect = false;
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.ReadOnly = true;
            dgvTurnos.RowHeadersVisible = false;
            dgvTurnos.RowHeadersWidth = 51;
            dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTurnos.Size = new Size(856, 425);
            dgvTurnos.TabIndex = 15;
            // 
            // buttonCancelar
            // 
            buttonCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonCancelar.Location = new Point(827, 546);
            buttonCancelar.Name = "buttonCancelar";
            buttonCancelar.Size = new Size(185, 29);
            buttonCancelar.TabIndex = 13;
            buttonCancelar.Text = "Cancelar Turno";
            buttonCancelar.UseVisualStyleBackColor = true;
            buttonCancelar.Click += buttonCancelar_Click;
            // 
            // textDNI
            // 
            textDNI.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textDNI.Location = new Point(256, 57);
            textDNI.Name = "textDNI";
            textDNI.Size = new Size(145, 27);
            textDNI.TabIndex = 12;
            // 
            // buttonBuscarDNI
            // 
            buttonBuscarDNI.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonBuscarDNI.Location = new Point(156, 54);
            buttonBuscarDNI.Name = "buttonBuscarDNI";
            buttonBuscarDNI.Size = new Size(94, 29);
            buttonBuscarDNI.TabIndex = 11;
            buttonBuscarDNI.Text = "Buscar DNI";
            buttonBuscarDNI.UseVisualStyleBackColor = true;
            buttonBuscarDNI.Click += buttonBuscarDNI_Click;
            // 
            // FormCancelarTurno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1901, 1033);
            Controls.Add(panelCancelar);
            Name = "FormCancelarTurno";
            Text = "FormCancelarTurno";
            Load += FormCancelarTurno_Load;
            panelCancelar.ResumeLayout(false);
            panelCancelar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelCancelar;
        private TextBox textDNI;
        private Button buttonBuscarDNI;
        private Button buttonCancelar;
        private DataGridView dgvTurnos;
        private Label lblPacienteInfo;
    }
}