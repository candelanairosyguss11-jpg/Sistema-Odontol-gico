using Sistema_Odontológico;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaUI
{
    public partial class FormDatosPaciente : Form
    {
        private readonly Paciente paciente;
        public FormDatosPaciente(Paciente paciente)
        {
            InitializeComponent();
            this.paciente = paciente;
        }
        private HistoriaClinica historia;

        private void FormDatosPaciente_Load(object sender, EventArgs e)
        {
            //para centar los controles
            CentrarControles();
            historia = Servicios.Historias.ObtenerPorPaciente(paciente.Id);

            label1.Text = "Nombre y Apellido: " + paciente.NombreCompleto;
            label6.Text = "DNI: " + paciente.DNI;
            label2.Text = "Teléfono: " + paciente.Telefono;
            label3.Text = "Correo: " + paciente.Correo;
            label4.Text = $"Fecha de Nacimiento: {paciente.FechaNacimiento:dd/MM/yyyy} ({paciente.Edad} años)";
            label5.Text = "Obra Social: " + (string.IsNullOrWhiteSpace(paciente.ObraSocial) ? "-" : paciente.ObraSocial);
            label7.Text = "Num. de Afiliado: " + (string.IsNullOrWhiteSpace(paciente.NumAfiliado) ? "-" : paciente.NumAfiliado);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        //
        private void CentrarControles()
        {
            if (this.Controls.Count == 0) return;

            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;

            // 1. Obtener los límites del bloque de controles
            foreach (Control c in this.Controls)
            {
                if (!c.Visible) continue;
                if (c.Left < minX) minX = c.Left;
                if (c.Top < minY) minY = c.Top;
                if (c.Right > maxX) maxX = c.Right;
                if (c.Bottom > maxY) maxY = c.Bottom;
            }

            int anchoBloque = maxX - minX;
            int altoBloque = maxY - minY;

            // 2. Calcular la nueva posición inicial centrada
            int nuevoInicioX = (this.ClientSize.Width - anchoBloque) / 2;
            int nuevoInicioY = (this.ClientSize.Height - altoBloque) / 2;

            // 3. Calcular cuánto debe moverse cada control
            int desplazamientoX = nuevoInicioX - minX;
            int desplazamientoY = nuevoInicioY - minY;

            // 4. Mover todos los controles manteniendo su posición relativa
            this.SuspendLayout();
            foreach (Control c in this.Controls)
            {
                c.Left += desplazamientoX;
                c.Top += desplazamientoY;
            }
            this.ResumeLayout();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
