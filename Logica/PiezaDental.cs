using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Sistema_Odontológico
{
    public enum EstadoPieza { Sano, Caries, Obturado, Corona, Endodoncia, Implante, Extraccion, Ausente }
    public class PiezaDental
    {
        public int Numero { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public EstadoPieza Estado { get; set; } = EstadoPieza.Sano;

        public string Comentario { get; set; } = string.Empty;
        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        public static bool EsNumeroValido(int numero)
        {
            int cuadrante = numero / 10;
            int diente = numero % 10;
            return cuadrante >= 1 && cuadrante <= 4 && diente >= 1 && diente <= 8;
        }
    }
}
