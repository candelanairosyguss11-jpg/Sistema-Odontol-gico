using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Sistema_Odontológico;

namespace SistemaUI
{
    public partial class FormTurnos : Form
    {
        public FormTurnos()
        {
            InitializeComponent();

        }

        private DataGridView dgvTurnos;
        private void FormTurnos_Load(object sender, EventArgs e)
        {
            
        }


        public void AbrirFormulario(Form formulario)
        {

            foreach (Control control in panelTurnos.Controls)
            {
                control.Dispose();
            }

            panelTurnos.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelTurnos.Controls.Add(formulario);
            formulario.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormAgregarTurno());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormReprogramarTurno());
        }

        private void buttonCancelarTurno_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FormCancelarTurno());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void VolverAlMenu()
        {
            panelMenuTurno.Visible = true;

            foreach (Control c in panelTurnos.Controls.Cast<Control>().ToList())
                c.Dispose();
            panelTurnos.Controls.Clear();
        }
        private void buttonVolver_Click(object sender, EventArgs e)
        {
            Form principal = Parent?.FindForm();

            BeginInvoke(new Action(() =>
            {
                if (principal is FormPrincipalSecretario secretario)
                    secretario.AbrirFormulario(new FormInicio());
                else if (principal is FormPrincipalOdontologo odontologo)
                    odontologo.AbrirFormulario(new FormInicio());
            }));
        }

        private void panelTurnos_Paint(object sender, PaintEventArgs e)
        {

        }

        
    }
}
