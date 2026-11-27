using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VersionLab.Models
{
    internal class Repositorio
    {
        private int _siguienteId;

        public string Nombre { get; }
        public Dictionary<string, Commit> Commits { get; }
        public Dictionary<string, Rama> Ramas { get; }
        public Rama RamaActual { get; set; }

        public Repositorio(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del repositorio no puede estar vacío.", nameof(nombre));

            Nombre = nombre.Trim();
            Commits = new Dictionary<string, Commit>(StringComparer.OrdinalIgnoreCase);
            Ramas = new Dictionary<string, Rama>(StringComparer.Ordinal);
            _siguienteId = 1;

            Commit commitInicial = new Commit(
                GenerarId(TipoCommit.Inicial),
                "Commit inicial",
                TipoCommit.Inicial
            );
            Commits[commitInicial.Id] = commitInicial;

            Rama main = new Rama("main", commitInicial);
            Ramas[main.Nombre] = main;
            RamaActual = main;
        }

        public string GenerarId(TipoCommit tipo = TipoCommit.Normal)
        {
            string prefijo = tipo == TipoCommit.Merge ? "M" : "C";
            string id = prefijo + _siguienteId.ToString("D3");
            _siguienteId++;
            return id;
        }
    }
}
