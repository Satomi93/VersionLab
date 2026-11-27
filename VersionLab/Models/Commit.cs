using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VersionLab.Models
{
    internal class Commit
    {
        private readonly List<Commit> _padres;

        public string Id { get; }
        public string Mensaje { get; }
        public DateTime FechaCreacion { get; }
        public TipoCommit Tipo { get; }
        public IReadOnlyList<Commit> Padres { get; }

        public Commit(string id, string mensaje, TipoCommit tipo, IEnumerable<Commit> padres = null)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("El ID del commit no puede estar vacío.", nameof(id));
            if (string.IsNullOrWhiteSpace(mensaje))
                throw new ArgumentException("El mensaje del commit no puede estar vacío.", nameof(mensaje));

            Id = id;
            Mensaje = mensaje.Trim();
            FechaCreacion = DateTime.Now;
            Tipo = tipo;

            _padres = padres != null ? padres.ToList() : new List<Commit>();
            Padres = new ReadOnlyCollection<Commit>(_padres);

            ValidarCardinalidadPadres();
        }

        private void ValidarCardinalidadPadres()
        {
            if (Tipo == TipoCommit.Inicial && _padres.Count != 0)
                throw new InvalidOperationException("El commit inicial no debe tener padres.");

            if (Tipo == TipoCommit.Normal && _padres.Count != 1)
                throw new InvalidOperationException("Un commit normal debe tener exactamente un padre.");

            if (Tipo == TipoCommit.Merge && _padres.Count != 2)
                throw new InvalidOperationException("Un commit de merge debe tener exactamente dos padres.");
        }

        public bool EsInicial()
        {
            return Tipo == TipoCommit.Inicial;
        }

        public bool EsMerge()
        {
            return Tipo == TipoCommit.Merge;
        }

        public override string ToString()
        {
            return Id + " - " + Mensaje + " (" + Tipo + ")";
        }
    }
}
