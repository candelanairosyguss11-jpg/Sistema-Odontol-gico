using System.Text.Json.Serialization;

namespace Sistema_Odontológico
{
    public class Odontologo : Usuario // HERENCIA
    {
        [JsonIgnore]
        public override string Rol //sobreescritura
        {
            get { return "Odontólogo"; }
        }
    }
}