namespace SistemaUI
{
    partial class FormOdontograma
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
            panelDientes = new Panel();
            label1 = new Label();
            textComentario = new TextBox();
            comboEstado = new ComboBox();
            labelPieza = new Label();
            buttonGuardarPieza = new Button();
            label2 = new Label();
            label3 = new Label();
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
            // panelDientes
            // 
            panelDientes.Location = new Point(24, 69);
            panelDientes.Name = "panelDientes";
            panelDientes.Size = new Size(830, 150);
            panelDientes.TabIndex = 7;
            panelDientes.Paint += panelDientes_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(333, 231);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 9;
            // 
            // textComentario
            // 
            textComentario.Location = new Point(485, 228);
            textComentario.Name = "textComentario";
            textComentario.Size = new Size(234, 27);
            textComentario.TabIndex = 2;
            textComentario.TextChanged += textComentario_TextChanged;
            // 
            // comboEstado
            // 
            comboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            comboEstado.FormattingEnabled = true;
            comboEstado.Location = new Point(194, 227);
            comboEstado.Name = "comboEstado";
            comboEstado.Size = new Size(151, 28);
            comboEstado.TabIndex = 1;
            comboEstado.SelectedIndexChanged += comboEstado_SelectedIndexChanged;
            // 
            // labelPieza
            // 
            labelPieza.AutoSize = true;
            labelPieza.Location = new Point(24, 231);
            labelPieza.Name = "labelPieza";
            labelPieza.Size = new Size(48, 20);
            labelPieza.TabIndex = 0;
            labelPieza.Text = "Pieza ";
            // 
            // buttonGuardarPieza
            // 
            buttonGuardarPieza.Location = new Point(751, 274);
            buttonGuardarPieza.Name = "buttonGuardarPieza";
            buttonGuardarPieza.Size = new Size(94, 29);
            buttonGuardarPieza.TabIndex = 8;
            buttonGuardarPieza.Text = "Guardar pieza";
            buttonGuardarPieza.UseVisualStyleBackColor = true;
            buttonGuardarPieza.Click += buttonGuardarPieza_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(385, 231);
            label2.Name = "label2";
            label2.Size = new Size(94, 20);
            label2.TabIndex = 10;
            label2.Text = "Comentario :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(127, 231);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 11;
            label3.Text = "Estado :";
            label3.Click += label3_Click;
            // 
            // FormOdontograma
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textComentario);
            Controls.Add(label1);
            Controls.Add(buttonGuardarPieza);
            Controls.Add(panelDientes);
            Controls.Add(labelPieza);
            Controls.Add(comboEstado);
            Controls.Add(buttonVolver);
            Name = "FormOdontograma";
            Text = "FormOdontograma";
            Load += FormOdontograma_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonVolver;
        private Panel panelDientes;
        private TextBox textComentario;
        private ComboBox comboEstado;
        private Label labelPieza;
        private Button buttonGuardarPieza;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}