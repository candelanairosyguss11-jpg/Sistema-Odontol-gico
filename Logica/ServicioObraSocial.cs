using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Sistema_Odontológico
{
    public class ServicioObraSocial
    {
        private readonly IRepositorio<ObraSocial> _repo; // ASOCIACION

        public ServicioObraSocial(IRepositorio<ObraSocial> repo)
        {
            _repo = repo;
        }

        public void Agregar(ObraSocial obra)
        {
            Validar(obra, 0);
            _repo.Agregar(obra);
        }

        public void Desactivar(int id) { CambiarEstado(id, false); }
        public void Reactivar(int id) { CambiarEstado(id, true); }

        public List<ObraSocial> ObtenerActivas() // para el combo del turno
        {
            return _repo.ObtenerTodos().Where(o => o.Activo).OrderBy(o => o.Nombre).ToList();
        }

        public List<ObraSocial> ObtenerTodas() // para la pantalla de gestión
        {
            return _repo.ObtenerTodos().OrderBy(o => o.Nombre).ToList();
        }

        private void Validar(ObraSocial obra, int idAExcluir)
        {
            if (string.IsNullOrWhiteSpace(obra.Nombre))
            {
                throw new InvalidOperationException("La obra social no tiene nombre.");
            }

            string buscado = obra.Nombre.Trim().ToLower();

            if (buscado == ObraSocial.AtencionParticular.ToLower())
            {
                throw new InvalidOperationException("\"Atención particular\" ya está disponible por defecto.");
            }

            ObraSocial existente = _repo.ObtenerTodos()
                .FirstOrDefault(o => o.Id != idAExcluir && o.Nombre.ToLower() == buscado);

            if (existente != null)
            {
                if (existente.Activo)
                {
                    throw new InvalidOperationException("Ya existe una obra social con ese nombre.");
                }
                throw new InvalidOperationException("Ya existe una obra social con ese nombre, pero está desactivada. Reactivala desde la lista.");
            }
        }

        private void CambiarEstado(int id, bool activo)
        {
            ObraSocial obra = _repo.ObtenerPorId(id);

            if (obra == null)
            {
                throw new InvalidOperationException("No existe esa obra social.");
            }

            obra.Activo = activo;
            _repo.Actualizar(obra);
        }
    }
}
