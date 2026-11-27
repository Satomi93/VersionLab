using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VersionLab.Models
{
    internal class Rama
    {
        public string Nombre { get; }
        public Commit CommitActual { get; private set; }

        public Rama(string nombre, Commit commitInicial)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la rama no puede estar vacío.", nameof(nombre));

            Nombre = nombre.Trim();
            CommitActual = commitInicial ?? throw new ArgumentNullException(nameof(commitInicial));
        }

        public void MoverA(Commit nuevoCommit)
        {
            CommitActual = nuevoCommit ?? throw new ArgumentNullException(nameof(nuevoCommit));
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
