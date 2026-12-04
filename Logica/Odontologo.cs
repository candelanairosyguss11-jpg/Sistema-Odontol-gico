using System.Text.Json.Serialization;

namespace Sistema_Odontológico
{
    public class Odontologo : Usuario // HERENCIA
    {
        [JsonIgnore]
        public override string Rol //sobreescritura //POLIMORFISMO de Usuario, comparte con secretario
        {
            get { return "Odontólogo"; }
        }
    }
}