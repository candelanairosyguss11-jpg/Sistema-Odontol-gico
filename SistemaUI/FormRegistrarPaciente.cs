using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaUI
{
    public partial class FormRegistrarPaciente : Form
    {
        public FormRegistrarPaciente()
        {
            InitializeComponent();
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            bool hayDatos = textDNI.Text.Trim() != "" || textNombre.Text.Trim() != "";

            if (hayDatos)
            {
                var respuesta = MessageBox.Show("¿Descartar los datos cargados?", "Cancelar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (respuesta != DialogResult.Yes) return;
            }
        }

        private void FormRegistrarPaciente_Load(object sender, EventArgs e)
        {
            Diseno.CentrarContenido(this);
        }
        
    }
}
