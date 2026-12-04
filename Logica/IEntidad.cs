using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_Odontológico
{
    public interface IEntidad // INTERFAZ implementada por HistoriaClinica y ObraSocial
    {
        int Id { get; set; }
    }
}