using Sistema_Odontológico;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SistemaUI
{
    public partial class FormAgregarTurno : Form
    {
        private const int HoraInicio = 8;
        private const int HoraFin = 21;
        private Paciente pacienteActual;
        private Usuario personalActual;   // persona del centro que todavía no es paciente

        public FormAgregarTurno()
        {
            InitializeComponent();
        }

        private void FormAgregarTurno_Load(object sender, EventArgs e)
        {
            comboBoxOdontologo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxOdontologo.DataSource = Servicios.Usuarios.ObtenerOdontologos();
            comboBoxOdontologo.DisplayMember = "NombreCompleto";
            comboBoxOdontologo.ValueMember = "Id";

            if (Sesion.OdontologoActual != null)
            {
                comboBoxOdontologo.SelectedValue = Sesion.OdontologoActual.Id;
                comboBoxOdontologo.Enabled = false;
            }

            CargarTratamientosDelOdontologo();

            dateTimePickerFechaTurno.MinDate = DateTime.Today;
            dateTimePicker1.MaxDate = DateTime.Today;
            dateTimePicker1.Value = DateTime.Today.AddYears(-25);

            CargarHoras();
            CargarObrasSociales();
        }

        // cargas iniciales

        private void CargarHoras()
        {
            List<string> horas = new List<string>();

            for (int minutos = HoraInicio * 60; minutos < HoraFin * 60; minutos += ServicioTurnos.BloqueMinutos)
            {
                horas.Add(TimeSpan.FromMinutes(minutos).ToString(@"hh\:mm"));
            }

            comboBoxHora.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxHora.DataSource = horas;
            comboBoxHora.SelectedIndex = 0;
        }

        private void CargarObrasSociales()
        {
            List<string> opciones = new List<string>();
            opciones.Add(ObraSocial.AtencionParticular);

            foreach (ObraSocial obra in Servicios.ObrasSociales.ObtenerActivas())
            {
                opciones.Add(obra.Nombre);
            }

            comboBoxObraSocial.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxObraSocial.DataSource = opciones;
            comboBoxObraSocial.SelectedIndex = 0; // por defecto: atención particular
        }

        private void CargarTratamientosDelOdontologo()
        {
            checkedListBoxTratamientos.Items.Clear();

            Odontologo odontologo = comboBoxOdontologo.SelectedItem as Odontologo;
            if (odontologo != null)
            {
                List<Tratamiento> activos = Servicios.Tratamientos.ObtenerActivosDeOdontologo(odontologo.Id);
                checkedListBoxTratamientos.Items.AddRange(activos.ToArray());
            }
        }

        // eventos de los controles

        private void comboBoxOdontologo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTratamientosDelOdontologo();
        }

        private void checkedListBoxTratamientos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // BeginInvoke: cuando se dispara este evento el tilde todavía no se actualizó
            BeginInvoke(new Action(CalcularDuracion));
        }

        private void CalcularDuracion()
        {
            int total = checkedListBoxTratamientos.CheckedItems.Cast<Tratamiento>().Sum(t => t.DuracionMinutos);

            if (total > 0)
            {
                // se redondea hacia arriba a bloques de 15 minutos
                int bloques = (int)Math.Ceiling(total / (double)ServicioTurnos.BloqueMinutos);
                int redondeado = bloques * ServicioTurnos.BloqueMinutos;
                numDuracion.Value = Math.Clamp(redondeado, Turno.DuracionMinima, Turno.DuracionMaxima);
            }
        }

        private void comboBoxObraSocial_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool particular = comboBoxObraSocial.Text == ObraSocial.AtencionParticular;
            textNumAfiliado.Enabled = !particular;

            if (particular)
            {
                textNumAfiliado.Clear();
            }
        }

        private void textDNI_TextChanged(object sender, EventArgs e)
        {
            // si cambian el DNI después de haber encontrado a alguien, se descarta ese paciente
            if (pacienteActual != null || personalActual != null)
            {
                LimpiarCamposPaciente();
                HabilitarCamposPaciente(true);
            }
        }

        // buscar paciente
        private void buttonBuscarDNI_Click(object sender, EventArgs e)
        {
            string dni = textDNI.Text.Trim();

            if (string.IsNullOrWhiteSpace(dni))
            {
                MessageBox.Show("Ingresá un DNI para buscar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // aviso temprano; el servicio también lo controla al guardar
            if (Validador.NormalizarDni(dni) == Sesion.Actual?.DNI)
            {
                MessageBox.Show("No podés agendarte un turno a vos mismo. Pedile a otra persona del centro que lo haga.",
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            personalActual = null;
            pacienteActual = Servicios.Pacientes.BuscarPorDni(dni);

            if (pacienteActual != null)
            {
                CargarDatosPersona(pacienteActual);
                dateTimePicker1.Value = pacienteActual.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
                MostrarObraSocialDelPaciente();

                HabilitarCamposPaciente(false);
                MessageBox.Show("Paciente encontrado: " + pacienteActual.NombreCompleto, "Paciente existente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // no es paciente todavía: se busca entre el personal del centro
            Usuario personal = Servicios.Usuarios.BuscarPorDni(dni);

            if (personal != null)
            {
                personalActual = personal;
                CargarDatosPersona(personal);
                HabilitarCamposPaciente(false);
                dateTimePicker1.Enabled = true;   // el personal no tiene fecha de nacimiento cargada
                MessageBox.Show(personal.NombreCompleto + " trabaja en el centro. Se cargaron sus datos; completá la fecha de nacimiento y la obra social.",
                                "Personal del centro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            LimpiarCamposPaciente();
            textDNI2.Text = Validador.NormalizarDni(dni);
            HabilitarCamposPaciente(true);
            MessageBox.Show("No se encontró un paciente con ese DNI. Completá los datos de alta rápida.", "Nuevo paciente", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CargarDatosPersona(Persona p)
        {
            textNombre.Text = p.Nombre;
            textApellido.Text = p.Apellido;
            textDNI2.Text = p.DNI;
            textTelefono.Text = p.Telefono;
            textCorreo.Text = p.Correo;
        }

        private void MostrarObraSocialDelPaciente()
        {
            string actual = pacienteActual.ObraSocial;
            if (string.IsNullOrWhiteSpace(actual))
            {
                actual = ObraSocial.AtencionParticular;
            }

            int posicion = comboBoxObraSocial.FindStringExact(actual);

            if (posicion < 0)
            {
                // su obra social fue desactivada: se agrega a la lista para no perderla
                List<string> opciones = (List<string>)comboBoxObraSocial.DataSource;
                opciones.Add(actual);
                comboBoxObraSocial.DataSource = null;
                comboBoxObraSocial.DataSource = opciones;
                posicion = comboBoxObraSocial.FindStringExact(actual);
            }

            comboBoxObraSocial.SelectedIndex = posicion;

            if (actual != ObraSocial.AtencionParticular)
            {
                textNumAfiliado.Text = pacienteActual.NumAfiliado;
            }
        }

        private void HabilitarCamposPaciente(bool habilitar)
        {
            textNombre.Enabled = habilitar;
            textApellido.Enabled = habilitar;
            textDNI2.Enabled = habilitar;
            textTelefono.Enabled = habilitar;
            textCorreo.Enabled = habilitar;
            dateTimePicker1.Enabled = habilitar;
        }

        private void LimpiarCamposPaciente()
        {
            pacienteActual = null;
            personalActual = null;
            textNombre.Clear();
            textApellido.Clear();
            textDNI2.Clear();
            textTelefono.Clear();
            textCorreo.Clear();
            dateTimePicker1.Value = DateTime.Today.AddYears(-25);

            if (comboBoxObraSocial.Items.Count > 0)
            {
                comboBoxObraSocial.SelectedIndex = 0;
            }
            textNumAfiliado.Clear();
        }

        // guardar
        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            bool pacienteRegistradoAhora = false;

            try
            {
                // 1) lo básico se valida ANTES de crear nada
                Odontologo odontologo = comboBoxOdontologo.SelectedItem as Odontologo;
                if (odontologo == null)
                {
                    throw new InvalidOperationException("Elegí un odontólogo.");
                }

                if (checkedListBoxTratamientos.CheckedItems.Count == 0)
                {
                    throw new InvalidOperationException("Elegí al menos un tratamiento.");
                }

                if (comboBoxHora.SelectedItem == null)
                {
                    throw new InvalidOperationException("Elegí la hora del turno.");
                }

                // la persona logueada no puede agendarse a sí misma (tampoco escribiendo su DNI en el alta rápida)
                string dniDelTurno = pacienteActual?.DNI ?? Validador.NormalizarDni(textDNI2.Text);
                if (dniDelTurno == Sesion.Actual?.DNI)
                {
                    throw new InvalidOperationException("No podés agendarte un turno a vos mismo. Pedile a otra persona del centro que lo haga.");
                }

                string obraSocial = comboBoxObraSocial.Text;
                string numAfiliado = textNumAfiliado.Text.Trim();

                // 2) paciente: alta rápida si es nuevo. si existe, se actualiza su obra social
                if (pacienteActual == null)
                {
                    Paciente nuevo = new Paciente();
                    nuevo.Nombre = textNombre.Text;
                    nuevo.Apellido = textApellido.Text;
                    nuevo.DNI = textDNI2.Text;
                    nuevo.Telefono = textTelefono.Text;
                    nuevo.Correo = textCorreo.Text;
                    nuevo.FechaNacimiento = DateOnly.FromDateTime(dateTimePicker1.Value);
                    nuevo.ObraSocial = obraSocial;
                    nuevo.NumAfiliado = numAfiliado;

                    Servicios.Pacientes.Registrar(nuevo);
                    pacienteActual = nuevo;
                    pacienteRegistradoAhora = true;
                    HabilitarCamposPaciente(false);
                }
                else if (pacienteActual.ObraSocial != obraSocial || pacienteActual.NumAfiliado != numAfiliado)
                {
                    pacienteActual.ObraSocial = obraSocial;
                    pacienteActual.NumAfiliado = numAfiliado;
                    Servicios.Pacientes.Actualizar(pacienteActual);
                }

                // 3) turno
                TimeSpan hora = TimeSpan.Parse(comboBoxHora.SelectedItem.ToString());

                Turno turno = new Turno();
                turno.PacienteId = pacienteActual.Id;
                turno.OdontologoId = odontologo.Id;
                turno.Inicio = dateTimePickerFechaTurno.Value.Date + hora;
                turno.DuracionMinutos = (int)numDuracion.Value;

                foreach (Tratamiento t in checkedListBoxTratamientos.CheckedItems)
                {
                    turno.TratamientosIds.Add(t.Id);
                }

                Servicios.Turnos.Agendar(turno, Sesion.Actual);

                MessageBox.Show("Turno agendado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                buttonVolver_Click(sender, e);
            }
            catch (InvalidOperationException ex)
            {
                MostrarErrorAlGuardar(ex.Message, pacienteRegistradoAhora);
            }
            catch (ArgumentException ex)
            {
                MostrarErrorAlGuardar(ex.Message, pacienteRegistradoAhora);
            }
        }


        private void MostrarErrorAlGuardar(string mensaje, bool pacienteRegistradoAhora)
        {
            if (pacienteRegistradoAhora)
            {
                mensaje += "\n\nEl paciente ya quedó registrado. Corregí el turno y volvé a guardar.";
            }

            MessageBox.Show(mensaje, "No se pudo agendar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            bool hayDatos = !string.IsNullOrWhiteSpace(textDNI.Text) || !string.IsNullOrWhiteSpace(textNombre.Text);

            if (hayDatos)
            {
                DialogResult respuesta = MessageBox.Show("¿Descartar los datos cargados?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (respuesta != DialogResult.Yes)
                {
                    return;
                }
            }

            buttonVolver_Click(sender, e);
        }

        private void buttonVolver_Click(object sender, EventArgs e)
        {
            FormTurnos turnos = Parent?.FindForm() as FormTurnos;
            BeginInvoke(new Action(() => turnos?.VolverAlMenu()));
        }


        // handlers vacíos que el Designer todavía referencia
        private void panelAltaRapida_Paint(object sender, PaintEventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label7_Click_1(object sender, EventArgs e) { }
        private void label7_Click_2(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void labelPaciente_Click(object sender, EventArgs e) { }
        private void dateTimePickerFechaTurno_ValueChanged(object sender, EventArgs e) { }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e) { }
        private void textCorreo_TextChanged(object sender, EventArgs e) { }
        private void textDNI2_TextChanged(object sender, EventArgs e) { }
        private void textTelefono_TextChanged(object sender, EventArgs e) { }
    }
}