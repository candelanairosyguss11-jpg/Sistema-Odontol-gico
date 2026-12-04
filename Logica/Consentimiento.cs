using System;

namespace Sistema_Odontológico
{
    public class Consentimiento : Documento // HERENCIA //Clase Abstracta: SUBCLASE de DOCUMENTO
    {
        public int TratamientoId { get; set; } // tratamiento al que corresponde //ASOCIACION
    }
}