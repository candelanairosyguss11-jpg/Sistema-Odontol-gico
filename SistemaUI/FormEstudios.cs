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
        }

        private void FormEstudios_Load(object sender, EventArgs e)
        {
            //para centar los controles
            CentrarControles();

            comboTipo.DataSource = Enum.GetValues(typeof(TipoEstudio));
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

        private void buttonAdjuntar_Click(object sender, EventArgs e)
        {
            using var dialogo = new OpenFileDialog { Filter = "Imágenes y PDF|*.jpg;*.jpeg;*.png;*.pdf" };
            if (dialogo.ShowDialog() != DialogResult.OK) return;

            try
            {
                Servicios.Historias.AgregarEstudioArchivo(historia.Id, Sesion.OdontologoActual,
                    dialogo.FileName, (TipoEstudio)comboTipo.SelectedItem, textComentario.Text.Trim());
                textComentario.Clear();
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
                Servicios.Historias.AgregarEstudioEnlace(historia.Id, Sesion.OdontologoActual,
                    textEnlace.Text.Trim(), textComentario.Text.Trim());
                textEnlace.Clear();
                textComentario.Clear();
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
    }
}
