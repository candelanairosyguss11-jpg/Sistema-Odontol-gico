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
    public partial class FormEstudios : Form
    {

        private readonly Paciente paciente;
        private HistoriaClinica historia;
        private List<Estudio> estudios = new();

        public FormEstudios(Paciente paciente)
        {
            InitializeComponent();
            this.paciente = paciente;
            Resize += (s, e) => Diseno.AjustarCentrado(this, panelCentral);
        }

        private void FormEstudios_Load(object sender, EventArgs e)
        {
            Diseno.AjustarCentrado(this, panelCentral);

            comboTipo.DataSource = Enum.GetValues(typeof(TipoEstudio));
            ActualizarOpcionesPorTipo();
            CargarEstudios();
        }

        private void CargarEstudios()
        {
            historia = Servicios.Historias.ObtenerPorPaciente(paciente.Id);
            estudios = historia.Estudios.OrderByDescending(x => x.FechaCarga).ToList();

            dgvEstudios.DataSource = estudios.Select(x => new
            {
                Fecha = x.FechaCarga.ToString("dd/MM/yyyy"),
                Tipo = x.Tipo.ToString(),
                Nombre = x.NombreOriginal,
                Comentario = x.Comentario
            }).ToList();
        }


        private void buttonAdjuntar_Click(object sender, EventArgs e)
        {
            using var dialogo = new OpenFileDialog { Filter = "Imágenes y PDF|*.jpg;*.jpeg;*.png;*.pdf" };
            if (dialogo.ShowDialog() != DialogResult.OK) return;

            try
            {
                Servicios.Historias.AgregarEstudioArchivo(historia.Id, Sesion.OdontologoActual,
                    dialogo.FileName, (TipoEstudio)comboTipo.SelectedItem, textAdjuntar.Text.Trim());
                textAdjuntar.Clear();
                //Servicios.Historias.AgregarEstudioArchivo(historia.Id, Sesion.OdontologoActual,
                //    dialogo.FileName, (TipoEstudio)comboTipo.SelectedItem, string.Empty);
                CargarEstudios();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is IOException)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Servicios.Historias.AgregarEstudioEnlace(historia.Id, Sesion.OdontologoActual, textEnlace.Text.Trim(), (TipoEstudio)comboTipo.SelectedItem, textAdjuntar.Text.Trim());
                textEnlace.Clear();
                textAdjuntar.Clear();
                CargarEstudios();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonAbrir_Click(object sender, EventArgs e)
        {
            if (dgvEstudios.CurrentRow == null) { MessageBox.Show("Elegí un estudio."); return; }
            Estudio estudio = estudios[dgvEstudios.CurrentRow.Index];

            try
            {
                if (estudio.EsEnlace) ServicioArchivos.AbrirEnlace(estudio.Enlace);
                else ServicioArchivos.Abrir(estudio.RutaRelativa);
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarOpcionesPorTipo();
        }

        private void ActualizarOpcionesPorTipo()
        {
            if (comboTipo.SelectedItem is not TipoEstudio tipo) return;

            bool permiteArchivo = tipo != TipoEstudio.Tomografia;
            bool permiteEnlace = tipo == TipoEstudio.Tomografia || tipo == TipoEstudio.Otro;

            buttonAdjuntar.Enabled = permiteArchivo;

            buttonAgregar.Enabled = permiteEnlace;
            textEnlace.Enabled = permiteEnlace;
            if (!permiteEnlace) textEnlace.Clear();   // no queda un enlace escrito de otro tipo
        }
    }
}
