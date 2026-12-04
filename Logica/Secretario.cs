using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Sistema_Odontológico
{
    public class Secretario : Usuario // HERENCIA
    {
        [JsonIgnore]
        public override string Rol // sobreescritura
        {
            get { return "Secretario"; }
        }
    }
}