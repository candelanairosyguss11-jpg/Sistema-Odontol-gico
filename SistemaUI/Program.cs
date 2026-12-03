using Sistema_Odontológico;

namespace SistemaUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            InicializarDatosPorDefecto();
            Application.Run(new FormLogin());
        }

        private static void InicializarDatosPorDefecto()
        {
            if (Servicios.Usuarios.ObtenerOdontologos().Count == 0)
            {
                var odontologo1 = new Odontologo
                {
                    Nombre = "Ana",
                    Apellido = "Martínez",
                    DNI = "11111111",
                    Correo = "ana.martinez@clinica.com",
                    Telefono = "1122334455"
                };
                odontologo1.EstablecerContrasena("Admin1234");
                Servicios.Usuarios.Registrar(odontologo1);

                // tratamiento base cargado para que pueda recibir turnos
                Servicios.Tratamientos.Agregar(new Tratamiento
                {
                    OdontologoId = odontologo1.Id,
                    Nombre = "Consulta general",
                    DuracionMinutos = 30
                });


                var odontologo2 = new Odontologo
                {
                    Nombre = "Lautaro",
                    Apellido = "Romero",
                    DNI = "22222222",
                    Correo = "lautaro.romero@clinica.com",
                    Telefono = "8877665544"
                };
                odontologo2.EstablecerContrasena("Admin1234");
                Servicios.Usuarios.Registrar(odontologo2);

                // tratamiento base cargado para que pueda recibir turnos
                Servicios.Tratamientos.Agregar(new Tratamiento
                {
                    OdontologoId = odontologo2.Id,
                    Nombre = "Consulta general",
                    DuracionMinutos = 30
                });


                var odontologo3 = new Odontologo
                {
                    Nombre = "Martina",
                    Apellido = "Acevedo",
                    DNI = "33333333",
                    Correo = "martina.acevedo@clinica.com",
                    Telefono = "11133344"
                };
                odontologo3.EstablecerContrasena("Admin1234");
                Servicios.Usuarios.Registrar(odontologo3);

                // tratamiento base cargado para que pueda recibir turnos
                Servicios.Tratamientos.Agregar(new Tratamiento
                {
                    OdontologoId = odontologo3.Id,
                    Nombre = "Consulta general",
                    DuracionMinutos = 30
                });
            }
            
            if (Servicios.Usuarios.ObtenerSecretarios().Count == 0)
            {
                var secretario1 = new Secretario
                {
                    Nombre = "Carlos",
                    Apellido = "Gómez",
                    DNI = "44444444",
                    Correo = "carlos.gomez@clinica.com",
                    Telefono = "1166778899"
                };
                secretario1.EstablecerContrasena("Admin1234");
                Servicios.Usuarios.Registrar(secretario1);


                var secretario2 = new Secretario
                {
                    Nombre = "Paula",
                    Apellido = "Rodriguez",
                    DNI = "55555555",
                    Correo = "paula.rodriguez@clinica.com",
                    Telefono = "2266778899"
                };
                secretario2.EstablecerContrasena("Admin1234");
                Servicios.Usuarios.Registrar(secretario2);
            }
        }
    }
}