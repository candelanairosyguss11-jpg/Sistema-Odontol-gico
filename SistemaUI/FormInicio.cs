using Sistema_Odontológico;
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SistemaUI
{
    public partial class FormInicio : Form
    {
        private const int HoraInicio = 8, HoraFin = 21;
        private const int AlturaFila = 45;
        private readonly CultureInfo cultura = new CultureInfo("es-AR");
        private readonly Odontologo odontologoFijo;
        private DateTime semanaInicio;

        public FormInicio() : this(null)
        {
        }

        public FormInicio(Odontologo odontologo)
        {
            InitializeComponent();
            this.odontologoFijo = odontologo;

            // Si es Secretario y entró a "Inicio" (sin seleccionar una agenda específica del menú)
            if (Sesion.EsSecretario && odontologoFijo == null)
            {
                MostrarResumenSecretario();
            }
            else
            {
                panelInicioSecretario.Visible = false;
                ConfigurarGrilla();
                IrASemana(DateTime.Today);
            }
        }

        private void MostrarResumenSecretario()
        {
            barra.Visible = false;
            grilla.Visible = false;
            panelInicioSecretario.Visible = true;
            panelInicioSecretario.BringToFront();

            if (Sesion.Actual != null)
                lblBienvenida.Text = $"Bienvenido/a, {Sesion.Actual.NombreCompleto}";

            lblSubtituloHoy.Text = $"Turnos de hoy ({DateTime.Today:dddd dd 'de' MMMM}) — Seleccioná una agenda en el menú lateral para ver la semana completa:";

            var odontologos = Servicios.Usuarios.ObtenerOdontologos();
            var turnosHoy = odontologos
                .SelectMany(o => Servicios.Turnos.ObtenerAgenda(o.Id, DateTime.Today))
                .OrderBy(t => t.Inicio)
                .Select(t =>
                {
                    var paciente = Servicios.Pacientes.ObtenerPorId(t.PacienteId);
                    var odontologo = odontologos.FirstOrDefault(o => o.Id == t.OdontologoId);
                    return new
                    {
                        Horario = $"{t.Inicio:HH:mm} - {t.Fin:HH:mm}",
                        Odontologo = odontologo?.NombreCompleto ?? "-",
                        Paciente = paciente?.NombreCompleto ?? $"Paciente #{t.PacienteId}",
                        DNI = paciente?.DNI ?? "-",
                        Tratamientos = Servicios.Turnos.ObtenerTextoTratamientos(t),
                        Estado = t.Estado.ToString()
                    };
                }).ToList();

            dgvTurnosHoy.DataSource = turnosHoy;
        }

        private void ConfigurarGrilla()
        {
            grilla.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grilla.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grilla.DefaultCellStyle.WrapMode = DataGridViewTriState.False; // una línea por bloque

            grilla.Columns.Clear();
            for (int i = 0; i < 7; i++)
            {
                DataGridViewTextBoxColumn columna = new DataGridViewTextBoxColumn();
                columna.SortMode = DataGridViewColumnSortMode.NotSortable;
                grilla.Columns.Add(columna);
            }

            grilla.Rows.Clear();
            int totalFilas = (HoraFin - HoraInicio) * 60 / ServicioTurnos.BloqueMinutos;

            for (int i = 0; i < totalFilas; i++)
            {
                int minutos = i * ServicioTurnos.BloqueMinutos;
                int hora = HoraInicio + minutos / 60;
                int minuto = minutos % 60;

                int idx = grilla.Rows.Add();
                grilla.Rows[idx].Height = AlturaFila;

                if (minuto == 0)
                {
                    grilla.Rows[idx].HeaderCell.Value = hora + ":00";
                }
                else
                {
                    grilla.Rows[idx].HeaderCell.Value = hora + ":" + minuto.ToString("00");
                }
            }
        }

        private int ObtenerOdontologoSeleccionadoId()
        {
            if (odontologoFijo != null)
                return odontologoFijo.Id;

            if (Sesion.OdontologoActual != null)
                return Sesion.OdontologoActual.Id;

            return 0;
        }

        private void IrASemana(DateTime fecha)
        {
            semanaInicio = fecha.Date.AddDays(-(int)fecha.DayOfWeek);
            string tituloMes = cultura.TextInfo.ToTitleCase(semanaInicio.AddDays(3).ToString("MMMM yyyy", cultura));
            lblMes.Text = odontologoFijo != null
                ? $"{tituloMes}  —  Agenda de {odontologoFijo.NombreCompleto}"
                : tituloMes;

            for (int i = 0; i < 7; i++)
            {
                DateTime dia = semanaInicio.AddDays(i);
                var col = grilla.Columns[i];
                col.HeaderText = $"{dia.ToString("ddd", cultura)}\n{dia.Day}";
                bool esHoy = dia == DateTime.Today;
                col.HeaderCell.Style.BackColor = esHoy ? Color.MediumPurple : Color.WhiteSmoke;
                col.HeaderCell.Style.ForeColor = esHoy ? Color.White : Color.Black;
            }
            CargarTurnos();
        }

        private void CargarTurnos()
        {
            foreach (DataGridViewRow fila in grilla.Rows)
            {
                foreach (DataGridViewCell c in fila.Cells)
                {
                    c.Value = null;
                    c.Tag = null;
                    c.ToolTipText = string.Empty;
                    c.Style.BackColor = Color.White;
                }
            }

            int odontologoId = ObtenerOdontologoSeleccionadoId();
            if (odontologoId <= 0)
            {
                return;
            }

            for (int i = 0; i < 7; i++)
            {
                DateTime dia = semanaInicio.AddDays(i);
                var turnosDelDia = Servicios.Turnos.ObtenerAgenda(odontologoId, dia);

                foreach (var turno in turnosDelDia)
                {
                    Paciente paciente = Servicios.Pacientes.ObtenerPorId(turno.PacienteId);
                    string nombrePaciente = "Paciente #" + turno.PacienteId;
                    if (paciente != null)
                    {
                        nombrePaciente = paciente.NombreCompleto;
                    }

                    string tratamientos = Servicios.Turnos.ObtenerTextoTratamientos(turno);
                    MostrarTurno(turno, nombrePaciente, tratamientos);
                }
            }
        }

        private void MostrarTurno(Turno turno, string paciente, string tratamientos)
        {
            int columna = (int)turno.Inicio.DayOfWeek;
            int minutosDesdeApertura = (turno.Inicio.Hour - HoraInicio) * 60 + turno.Inicio.Minute;
            int filaInicio = minutosDesdeApertura / ServicioTurnos.BloqueMinutos;
            int bloques = (int)Math.Ceiling(turno.DuracionMinutos / (double)ServicioTurnos.BloqueMinutos);

            string texto = turno.Inicio.ToString("HH:mm") + " " + paciente + " (" + tratamientos + ")";
            string detalle = turno.Inicio.ToString("HH:mm") + " - " + turno.Fin.ToString("HH:mm") + "\n" + paciente + "\n" + tratamientos + "\nEstado: " + turno.Estado;
            Color color = ColorDelTurno(turno.Estado);

            for (int b = 0; b < bloques; b++)
            {
                int fila = filaInicio + b;
                if (fila < 0 || fila >= grilla.Rows.Count)
                {
                    continue;
                }

                DataGridViewCell celda = grilla.Rows[fila].Cells[columna];

                if (b == 0)
                {
                    celda.Value = texto;
                }
                else
                {
                    celda.Value = string.Empty;
                }

                celda.Tag = turno;
                celda.ToolTipText = detalle;
                celda.Style.BackColor = color;
            }
        }

        private Color ColorDelTurno(EstadoTurno estado)
        {
            if (estado == EstadoTurno.Asistio)
            {
                return Color.LightGreen;
            }

            if (estado == EstadoTurno.NoAsistio)
            {
                return Color.LightCoral;
            }

            return Color.LightSkyBlue;
        }

        private void btnAnt_Click(object sender, EventArgs e) => IrASemana(semanaInicio.AddDays(-7));
        private void btnHoy_Click(object sender, EventArgs e) => IrASemana(DateTime.Today);
        private void btnSig_Click(object sender, EventArgs e) => IrASemana(semanaInicio.AddDays(7));

        private void Grilla_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grilla.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag is not Turno turno) return;

            if (turno.Estado != EstadoTurno.Pendiente)
            {
                MessageBox.Show($"Este turno ya figura como: {turno.Estado}.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var respuesta = MessageBox.Show(
                "¿El paciente asistió al turno?\n\n• Sí: Marcar como Asistió\n• No: Marcar como No Asistió\n• Cancelar: Salir sin cambios",
                "Registrar asistencia",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Cancel) return;

            try
            {
                Servicios.Turnos.MarcarAsistencia(turno.Id, respuesta == DialogResult.Yes);
                CargarTurnos();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormInicio_Load(object sender, EventArgs e) { }

        private void lblBienvenida_Click(object sender, EventArgs e)
        {

        }
    }
}