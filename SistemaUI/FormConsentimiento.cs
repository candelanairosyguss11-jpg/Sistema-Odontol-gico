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
    public partial class FormConsentimiento : Form
    {
        private readonly Paciente paciente;
        private HistoriaClinica historia;
        private List<Consentimiento> consentimientos = new();

        public FormConsentimiento(Paciente paciente)
        {
            InitializeComponent();
            this.paciente = paciente;
            Resize += (s, e) => Diseno.AjustarCentrado(this, panelCentral);

        }
        private void FormConsentimiento_Load(object sender, EventArgs e)
        {
            Diseno.AjustarCentrado(this, panelCentral);
            comboTratamientos.DataSource = Servicios.Tratamientos.ObtenerActivosDeOdontologo(Sesion.OdontologoActual.Id);
            CargarConsentimientos();
        }

        private void CargarConsentimientos()
        {
            historia = Servicios.Historias.ObtenerPorPaciente(paciente.Id);
            consentimientos = historia.Consentimientos.OrderByDescending(x => x.FechaCarga).ToList();

            dgvConsentimientos.DataSource = consentimientos.Select(x => new
            {
                Fecha = x.FechaCarga.ToString("dd/MM/yyyy"),
                Tratamiento = Servicios.Tratamientos.ObtenerPorId(x.TratamientoId)?.Nombre,
                Archivo = x.NombreOriginal,
                Comentario = x.Comentario
            }).ToList();
        }

        private void buttonAdjuntar_Click(object sender, EventArgs e)
        {
            if (comboTratamientos.SelectedItem is not Tratamiento tratamiento)
            {
                MessageBox.Show("Primero cargá tratamientos desde Configuración.");
                return;
            }

            using var dialogo = new OpenFileDialog { Filter = "Imágenes y PDF|*.jpg;*.jpeg;*.png;*.pdf" };
            if (dialogo.ShowDialog() != DialogResult.OK) return;

            try
            {
                Servicios.Historias.AgregarConsentimiento(historia.Id, Sesion.OdontologoActual,
                    dialogo.FileName, tratamiento.Id, textComentario.Text.Trim());
                textComentario.Clear();
                CargarConsentimientos();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is IOException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonAbrir_Click(object sender, EventArgs e)
        {
            if (dgvConsentimientos.CurrentRow == null) { MessageBox.Show("Elegí un consentimiento."); return; }

            try { ServicioArchivos.Abrir(consentimientos[dgvConsentimientos.CurrentRow.Index].RutaRelativa); }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
