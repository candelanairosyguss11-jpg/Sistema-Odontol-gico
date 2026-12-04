using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using Sistema_Odontológico;

namespace SistemaUI
{
    public partial class FormLogin : Form
    {
        private FormClosingEventHandler FormPrincipal_FormClosing;

        public FormLogin()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar = !checkMostar.Checked;

        }

        private void titulo_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void buttonCancelar_Click(object sender, EventArgs e) => Application.Exit();


        private void textContraseña_TextChanged(object sender, EventArgs e)
        {

        }


        private void FormLogin_Load(object sender, EventArgs e)
        {
            comboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRol.Items.Clear();
            comboRol.Items.Add("Odontólogo");
            comboRol.Items.Add("Secretario");
            comboRol.SelectedIndex = -1;
            Diseno.CentrarContenido(this);
        }

        private void buttonIngresar_Click(object sender, EventArgs e)
        {
            if (comboRol.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná un rol.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dni = textDNI.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(dni) || string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Ingresá tu DNI y contraseña.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form principal;
            string rolSeleccionado = comboRol.SelectedItem.ToString();

            if (rolSeleccionado == "Odontólogo")
            {
                Odontologo odontologo = Servicios.Usuarios.IniciarSesionOdontologo(dni, contrasena);
                if (odontologo == null)
                {
                    MessageBox.Show("DNI o contraseña incorrectos, o usuario inactivo.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Sesion.Actual = odontologo;
                principal = new FormPrincipalOdontologo();
            }
            else if (rolSeleccionado == "Secretario")
            {
                Secretario secretario = Servicios.Usuarios.IniciarSesionSecretario(dni, contrasena);
                if (secretario == null)
                {
                    MessageBox.Show("DNI o contraseña incorrectos, o usuario inactivo.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Sesion.Actual = secretario;
                principal = new FormPrincipalSecretario();
            }
            else
            {
                return;
            }

            principal.FormClosed += (s, args) =>
            {
                Sesion.Cerrar();
                textDNI.Clear();
                txtContrasena.Clear();
                comboRol.SelectedIndex = -1;
                this.Show();
            };

            principal.Show();
            this.Hide();
        }

        private void comboRol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textDNI_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
