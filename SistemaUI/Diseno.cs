using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaUI
{
    public static class Diseno
    {
        // el panel ocupa un porcentaje del formulario y queda centrado
        public static void AjustarCentrado(Control formulario, Control panel,
                                           double anchoPct = 0.9, double altoPct = 0.92)
        {
            if (formulario.ClientSize.Width == 0 || formulario.ClientSize.Height == 0) return;

            panel.Width = (int)(formulario.ClientSize.Width * anchoPct);
            panel.Height = (int)(formulario.ClientSize.Height * altoPct);
            panel.Left = (formulario.ClientSize.Width - panel.Width) / 2;
            panel.Top = (formulario.ClientSize.Height - panel.Height) / 2;
        }

        // centra un control en horizontal dentro de su contenedor
        public static void CentrarHorizontal(Control hijo)
        {
            if (hijo.Parent == null) return;
            hijo.Left = Math.Max(0, (hijo.Parent.ClientSize.Width - hijo.Width) / 2);
        }
    }
}