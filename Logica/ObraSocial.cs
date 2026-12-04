using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_Odontológico
{
    public class ObraSocial : IEntidad //INTERFAZ
    {
        public const string AtencionParticular = "Atención particular";

        public int Id { get; set; } // de IEntidad

        public string Nombre
        {
            get;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre de la obra social no puede estar vacío.");
                }
                field = value.Trim();
            }
        }

        public bool Activo { get; set; } = true; // baja lógica, como los tratamientos

        public override string ToString()// POLIMORFISMO de la clase base object
        {
            return Nombre;
        }
    }
}