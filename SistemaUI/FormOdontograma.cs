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
    public partial class FormOdontograma : Form
    {
        private readonly Paciente paciente;
        private HistoriaClinica historia;
        private readonly Dictionary<int, Button> botones = new();
        private int piezaElegida;
        public FormOdontograma(Paciente paciente)
        {
            InitializeComponent();
            this.paciente = paciente;
        }

        private void FormOdontograma_Load(object sender, EventArgs e)
        {
            //para centar los controles
            CentrarControles();

            comboEstado.DataSource = Enum.GetValues(typeof(EstadoPieza));
            ConstruirDientes();
            CargarHistoria();
        }

        private static readonly Dictionary<EstadoPieza, Color> colores = new()
        {
          { EstadoPieza.Sano, Color.White },
          { EstadoPieza.Caries, Color.IndianRed },
          { EstadoPieza.Obturado, Color.SkyBlue },
          { EstadoPieza.Corona, Color.Gold },
          { EstadoPieza.Endodoncia, Color.Plum },
          { EstadoPieza.Implante, Color.LightGreen },
          { EstadoPieza.Extraccion, Color.Orange },
          { EstadoPieza.Ausente, Color.LightGray }
        };

        private void ConstruirDientes()
        {
            int[][] filas =
            {
        new[] { 18, 17, 16, 15, 14, 13, 12, 11, 21, 22, 23, 24, 25, 26, 27, 28 },
        new[] { 48, 47, 46, 45, 44, 43, 42, 41, 31, 32, 33, 34, 35, 36, 37, 38 }
    };

            for (int f = 0; f < 2; f++)
            {
                for (int i = 0; i < 16; i++)
                {
                    int numero = filas[f][i];
                    var boton = new Button
                    {
                        Text = numero.ToString(),
                        Tag = numero,
                        Width = 46,
                        Height = 46,
                        Left = 10 + i * 48 + (i >= 8 ? 20 : 0),   // separa los dos lados
                        Top = 10 + f * 70,
                        BackColor = Color.White
                    };
                    boton.Click += Diente_Click;
                    panelDientes.Controls.Add(boton);
                    botones[numero] = boton;
                }
            }
        }

        private void CargarHistoria()
        {
            historia = Servicios.Historias.ObtenerPorPaciente(paciente.Id);

            foreach (var par in botones)
            {
                PiezaDental pieza = historia.Odontograma.FirstOrDefault(p => p.Numero == par.Key);
                par.Value.BackColor = colores[pieza?.Estado ?? EstadoPieza.Sano];
            }
        }

        private void Diente_Click(object sender, EventArgs e)
        {
            piezaElegida = (int)((Button)sender).Tag;
            labelPieza.Text = "Pieza " + piezaElegida;

            PiezaDental pieza = historia.Odontograma.FirstOrDefault(p => p.Numero == piezaElegida);
            comboEstado.SelectedItem = pieza?.Estado ?? EstadoPieza.Sano;
            textComentario.Text = pieza?.Comentario ?? "";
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

        private void textComentario_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonGuardarPieza_Click(object sender, EventArgs e)
        {
            if (piezaElegida == 0) { MessageBox.Show("Elegí una pieza."); return; }

            try
            {
                Servicios.Historias.RegistrarPieza(historia.Id, Sesion.OdontologoActual,
                    piezaElegida, (EstadoPieza)comboEstado.SelectedItem, textComentario.Text);
                CargarHistoria();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panelDientes_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
