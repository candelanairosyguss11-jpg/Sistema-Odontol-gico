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
        private Paciente paciente;
        private HistoriaClinica historia;

        public FormDatosPaciente(Paciente paciente)
        {
            InitializeComponent();
            this.paciente = paciente;
        }

        private void FormDatosPaciente_Load(object sender, EventArgs e)
        { 
            historia = Servicios.Historias.ObtenerPorPaciente(paciente.Id);

            dtpFechaNacimiento.MaxDate = DateTime.Today;
            dtpFechaNacimiento.MinDate = DateTime.Today.AddYears(-120);

            CargarDatos();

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

       
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void CargarDatos()
        {
            textNombre.Text = paciente.Nombre;
            textApellido.Text = paciente.Apellido;
            textDNI.Text = paciente.DNI;
            textTelefono.Text = paciente.Telefono;
            textCorreo.Text = paciente.Correo;

            DateTime nacimiento = paciente.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
            dtpFechaNacimiento.Value = nacimiento < dtpFechaNacimiento.MinDate || nacimiento > dtpFechaNacimiento.MaxDate
                ? dtpFechaNacimiento.MaxDate : nacimiento;

            CargarObrasSociales();
            textNumAfiliado.Text = paciente.NumAfiliado;

            if (historia != null)
            {
                textAntecedentes.Text = historia.Antecedentes;
                textAlergias.Text = historia.Alergias;
                textMedicacion.Text = historia.Medicacion;
                textMotivo.Text = historia.MotivoConsultaInicial;
            }
        }


        private void CargarObrasSociales()
        {
            var opciones = new List<string> { ObraSocial.AtencionParticular };
            opciones.AddRange(Servicios.ObrasSociales.ObtenerActivas().Select(o => o.Nombre));   // ajustá al nombre de tu método

            // si la obra social del paciente fue desactivada, igual se muestra
            string actual = string.IsNullOrWhiteSpace(paciente.ObraSocial) ? ObraSocial.AtencionParticular : paciente.ObraSocial;
            if (!opciones.Contains(actual)) opciones.Add(actual);

            comboObraSocial.DataSource = opciones;
            comboObraSocial.SelectedItem = actual;
        }


        private void comboObraSocial_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool particular = comboObraSocial.Text == ObraSocial.AtencionParticular;
            textNumAfiliado.Enabled = !particular;
            if (particular) textNumAfiliado.Clear();
        }

        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // se arma una copia: los setters validan cada dato, y si algo falla el paciente original no queda a medias
                var modificado = new Paciente
                {
                    Id = paciente.Id,
                    Nombre = textNombre.Text,
                    Apellido = textApellido.Text,
                    DNI = textDNI.Text,
                    Telefono = textTelefono.Text,
                    Correo = textCorreo.Text,
                    FechaNacimiento = DateOnly.FromDateTime(dtpFechaNacimiento.Value),
                    ObraSocial = comboObraSocial.Text,
                    NumAfiliado = textNumAfiliado.Text.Trim(),
                    Domicilio = paciente.Domicilio
                };

                Servicios.Pacientes.Actualizar(modificado);
                paciente = modificado;

                if (historia != null)
                {
                    historia.Antecedentes = textAntecedentes.Text.Trim();
                    historia.Alergias = textAlergias.Text.Trim();
                    historia.Medicacion = textMedicacion.Text.Trim();
                    historia.MotivoConsultaInicial = textMotivo.Text.Trim();
                    Servicios.Historias.ActualizarDatos(historia, Sesion.OdontologoActual);
                }

                MessageBox.Show("Datos guardados.");
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
            {
                MessageBox.Show(ex.Message, "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonDescartar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
