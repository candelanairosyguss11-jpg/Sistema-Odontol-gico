using System;

namespace Sistema_Odontológico
{
    public class Consentimiento : Documento // HERENCIA
    {
        public int TratamientoId { get; set; } // tratamiento al que corresponde
    }
}