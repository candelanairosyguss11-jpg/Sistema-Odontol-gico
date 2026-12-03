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
    public partial class FormObservaciones : Form
    {
        private readonly Paciente paciente;
        private HistoriaClinica historia;

        public FormObservaciones(Paciente paciente)
        {
            InitializeComponent();
            this.paciente = paciente;
            Resize += (s, e) => Diseno.AjustarCentrado(this, panelCentral);
        }

        private void FormObservaciones_Load(object sender, EventArgs e)
        {
            Diseno.AjustarCentrado(this, panelCentral);

            historia = Servicios.Historias.ObtenerPorPaciente(paciente.Id);
            MostrarObservaciones();
        }

        private void MostrarObservaciones()
        {
            historia = Servicios.Historias.ObtenerPorPaciente(paciente.Id);

            if (historia == null)
            {
                MessageBox.Show("Este paciente todavía no tiene historia clínica. Crearla desde la lista de pacientes.");
                return;
            }

            var odontologos = Servicios.Usuarios.ObtenerOdontologos();

            dgvNuevasObservaciones.AutoGenerateColumns = true;
            dgvNuevasObservaciones.DataSource = null;
            dgvNuevasObservaciones.DataSource = historia.Observaciones
                .OrderByDescending(o => o.Fecha)
                .Select(o => new
                {
                    Fecha = o.Fecha.ToString("dd/MM/yyyy"),
                    Hora = o.Fecha.ToString("HH:mm"),
                    Odontologo = odontologos.FirstOrDefault(x => x.Id == o.OdontologoId)?.NombreCompleto,
                    Observacion = o.Texto
                }).ToList();

            AjustarColumnas();
        }

        private void AjustarColumnas()
        {
            var g = dgvNuevasObservaciones;
            if (g.Columns.Count == 0) return;

            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // las tres primeras se ajustan a su contenido
            g.Columns["Fecha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            g.Columns["Hora"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            g.Columns["Odontologo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            // la observación ocupa todo el espacio que sobra
            g.Columns["Observacion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            g.Columns["Observacion"].HeaderText = "Observación";
            g.Columns["Odontologo"].HeaderText = "Odontólogo";

            // los textos largos se parten en varias líneas en lugar de cortarse
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            if (historia == null) return;
            try
            {
                Servicios.Historias.AgregarObservacion(historia.Id, Sesion.OdontologoActual, textNuevaObservacion.Text, null);
                textNuevaObservacion.Clear();
                MostrarObservaciones();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonVolver_Click(object sender, EventArgs e)
        {
            var historias = Parent?.FindForm() as FormHistoriasClinicas;
            var principal = historias?.Parent?.FindForm() as FormPrincipalOdontologo;

            // BeginInvoke: AbrirFormulario destruye este form, así que se hace cuando el evento ya terminó
            BeginInvoke(new Action(() => principal?.AbrirFormulario(new FormListaPacientes())));
        }

        private void dgvNuevasObservaciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelSuperior_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }

}
