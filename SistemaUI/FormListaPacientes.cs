using Sistema_Odontológico;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaUI
{
    public partial class FormListaPacientes : Form
    {
        public FormListaPacientes()
        {
            InitializeComponent();
        }

        private void FormListaPaciente_Load(object sender, EventArgs e)
        {
            ConfigurarGrilla();
            MostrarPacientes(Servicios.Pacientes.ObtenerTodos());
        }

        private void ConfigurarGrilla()
        {
            dataGridViewPacientes.ReadOnly = true;
            dataGridViewPacientes.AllowUserToAddRows = false;
            dataGridViewPacientes.MultiSelect = false;
            dataGridViewPacientes.RowHeadersVisible = false;
            dataGridViewPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // columnas fijas y en orden: no dependen de cómo el DataGridView las genere
            dataGridViewPacientes.AutoGenerateColumns = false;
            dataGridViewPacientes.Columns.Clear();
            AgregarColumna("NombreCompleto", "Nombre y apellido", null);
            AgregarColumna("DNI", "DNI", null);
            AgregarColumna("Telefono", "Teléfono", null);
            AgregarColumna("Correo", "Correo", null);
            AgregarColumna("FechaNacimiento", "Fecha de nacimiento", "dd/MM/yyyy");
            AgregarColumna("Edad", "Edad", null);
            AgregarColumna("ObraSocial", "Obra social", null);
            AgregarColumna("NumAfiliado", "N.º de afiliado", null);
        }

        private void AgregarColumna(string propiedad, string titulo, string formato)
        {
            DataGridViewTextBoxColumn columna = new DataGridViewTextBoxColumn();
            columna.Name = propiedad;
            columna.DataPropertyName = propiedad;
            columna.HeaderText = titulo;

            if (formato != null)
            {
                columna.DefaultCellStyle.Format = formato;
            }

            dataGridViewPacientes.Columns.Add(columna);
        }

        private void MostrarPacientes(List<Paciente> lista)
        {
            dataGridViewPacientes.DataSource = lista;
        }

        private void textBuscarPaciente_TextChanged(object sender, EventArgs e)
        {
            // el servicio busca por nombre, apellido o DNI; con texto vacío devuelve todos
            MostrarPacientes(Servicios.Pacientes.BuscarPorNombre(textBuscarPaciente.Text));
        }

        private void dataGridViewPacientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            AbrirHistoria();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirHistoria();
        }

        private void AbrirHistoria()
        {
            if (dataGridViewPacientes.CurrentRow == null)
            {
                MessageBox.Show("Elegí un paciente de la lista.");
                return;
            }

            Paciente paciente = (Paciente)dataGridViewPacientes.CurrentRow.DataBoundItem;

            try
            {
                // si no tiene historia se crea; si ya tiene, se abre la existente
                if (Servicios.Historias.ObtenerPorPaciente(paciente.Id) == null)
                {
                    HistoriaClinica nueva = new HistoriaClinica();
                    nueva.PacienteId = paciente.Id;
                    Servicios.Historias.Crear(nueva, Sesion.OdontologoActual);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            FormPrincipalOdontologo principal = Parent.FindForm() as FormPrincipalOdontologo;

            // BeginInvoke: AbrirFormulario destruye este form, así que se hace cuando el evento ya terminó
            BeginInvoke(new Action(() => principal.AbrirFormulario(new FormHistoriasClinicas(paciente))));
        }

        private void panelContenido_Paint_2(object sender, PaintEventArgs e) { }
    }
}