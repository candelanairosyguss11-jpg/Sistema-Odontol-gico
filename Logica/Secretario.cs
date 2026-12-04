using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Sistema_Odontológico
{
    public class Secretario : Usuario // HERENCIA //SUBCLASE de Usuario
    {
        [JsonIgnore]
        public override string Rol // sobreescritura //POLIMORFISMO de Usuario
        {
            get { return "Secretario"; }
        }
    }
}