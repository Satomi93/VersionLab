using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VersionLab.Models;

namespace VersionLab.Services
{
    internal class GestorVersiones
    {
        private Repositorio _repositorio;

        public Repositorio RepositorioActual
        {
            get
            {
                if (_repositorio == null)
                    throw new InvalidOperationException("No hay un repositorio activo.");
                return _repositorio;
            }
        }

        public Repositorio CrearRepositorio(string nombre)
        {
            _repositorio = new Repositorio(nombre);
            return _repositorio;
        }

        public Commit CrearCommit(string mensaje)
        {
            Repositorio repo = RepositorioActual;
            Commit padreActual = repo.RamaActual.CommitActual;

            string id = repo.GenerarId(TipoCommit.Normal);
            Commit nuevoCommit = new Commit(id, mensaje, TipoCommit.Normal, new[] { padreActual });

            repo.Commits[nuevoCommit.Id] = nuevoCommit;
            repo.RamaActual.MoverA(nuevoCommit);

            return nuevoCommit;
        }

        public Rama CrearRama(string nombre, string desdeCommitId)
        {
            Repositorio repo = RepositorioActual;

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la rama no puede estar vacío.");

            string nombreLimpio = nombre.Trim();
            if (repo.Ramas.ContainsKey(nombreLimpio))
                throw new InvalidOperationException("Ya existe una rama llamada '" + nombreLimpio + "'.");

            Commit commitBase;
            if (!repo.Commits.TryGetValue(desdeCommitId.Trim(), out commitBase))
                throw new KeyNotFoundException("No existe el commit '" + desdeCommitId + "'.");

            Rama nuevaRama = new Rama(nombreLimpio, commitBase);
            repo.Ramas[nuevaRama.Nombre] = nuevaRama;
            return nuevaRama;
        }

        public void CambiarRama(string nombre)
        {
            Repositorio repo = RepositorioActual;
            Rama rama;
            if (!repo.Ramas.TryGetValue(nombre.Trim(), out rama))
                throw new KeyNotFoundException("No existe la rama '" + nombre + "'.");

            repo.RamaActual = rama;
        }

        public List<Commit> ObtenerHistorial(Rama rama)
        {
            if (rama == null)
                throw new ArgumentNullException(nameof(rama));

            List<Commit> resultado = new List<Commit>();
            HashSet<string> visitados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Queue<Commit> cola = new Queue<Commit>();

            visitados.Add(rama.CommitActual.Id);
            cola.Enqueue(rama.CommitActual);

            while (cola.Count > 0)
            {
                Commit actual = cola.Dequeue();
                resultado.Add(actual);

                foreach (Commit padre in actual.Padres)
                {
                    if (visitados.Add(padre.Id))
                    {
                        cola.Enqueue(padre);
                    }
                }
            }

            return resultado;
        }

        public Dictionary<string, int> ObtenerDistancias(Commit inicio)
        {
            if (inicio == null)
                throw new ArgumentNullException(nameof(inicio));

            Dictionary<string, int> distancias = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                [inicio.Id] = 0
            };

            Queue<Commit> cola = new Queue<Commit>();
            cola.Enqueue(inicio);

            while (cola.Count > 0)
            {
                Commit actual = cola.Dequeue();
                int distanciaActual = distancias[actual.Id];

                foreach (Commit padre in actual.Padres)
                {
                    if (!distancias.ContainsKey(padre.Id))
                    {
                        distancias[padre.Id] = distanciaActual + 1;
                        cola.Enqueue(padre);
                    }
                }
            }

            return distancias;
        }

        public Commit RealizarMerge(string nombreOrigen, string nombreDestino)
        {
            Repositorio repo = RepositorioActual;

            Rama origen;
            if (!repo.Ramas.TryGetValue(nombreOrigen.Trim(), out origen))
                throw new KeyNotFoundException("La rama origen '" + nombreOrigen + "' no existe.");

            Rama destino;
            if (!repo.Ramas.TryGetValue(nombreDestino.Trim(), out destino))
                throw new KeyNotFoundException("La rama destino '" + nombreDestino + "' no existe.");

            if (string.Equals(origen.Nombre, destino.Nombre, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Las ramas origen y destino deben ser diferentes.");

            Commit ancestro = BuscarAncestroComunConTraza(origen.CommitActual, destino.CommitActual).Ancestro;
            if (ancestro == null)
                throw new InvalidOperationException("Las ramas no comparten un ancestro común en este repositorio.");

            if (EsAlcanzable(destino.CommitActual, origen.CommitActual))
            {
                throw new InvalidOperationException(
                    "La rama '" + destino.Nombre + "' ya incluye el commit '" +
                    origen.CommitActual.Id + "' de la rama '" + origen.Nombre + "'."
                );
            }

            List<Commit> historialDestino = ObtenerHistorial(destino);
            bool origenYaIntegrado = historialDestino.Any(
                c => string.Equals(c.Id, origen.CommitActual.Id, StringComparison.OrdinalIgnoreCase)
            );

            if (origenYaIntegrado)
                throw new InvalidOperationException(
                    "La rama '" + destino.Nombre + "' ya contiene el commit '" + origen.CommitActual.Id + "' de '" + origen.Nombre + "'."
                );

            string idMerge = repo.GenerarId(TipoCommit.Merge);
            string mensaje = "Merge de " + origen.Nombre + " en " + destino.Nombre;

            Commit commitMerge = new Commit(
                idMerge,
                mensaje,
                TipoCommit.Merge,
                new[] { destino.CommitActual, origen.CommitActual }
            );

            repo.Commits[commitMerge.Id] = commitMerge;
            destino.MoverA(commitMerge);
            repo.RamaActual = destino;

            return commitMerge;
        }

        public bool EsAlcanzable(Commit desde, Commit objetivo)
        {
            if (desde == null || objetivo == null)
                throw new ArgumentNullException("Los commits para verificar alcanzabilidad no pueden ser nulos.");

            if (string.Equals(desde.Id, objetivo.Id, StringComparison.OrdinalIgnoreCase))
                return true;

            HashSet<string> visitados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Queue<Commit> cola = new Queue<Commit>();

            visitados.Add(desde.Id);
            cola.Enqueue(desde);

            while (cola.Count > 0)
            {
                Commit actual = cola.Dequeue();
                foreach (Commit padre in actual.Padres)
                {
                    if (string.Equals(padre.Id, objetivo.Id, StringComparison.OrdinalIgnoreCase))
                        return true;

                    if (visitados.Add(padre.Id))
                        cola.Enqueue(padre);
                }
            }

            return false;
        }

        public ResultadoAncestroDetalle BuscarAncestroComunConTraza(Commit commitA, Commit commitB)
        {
            Repositorio repo = RepositorioActual;
            if (commitA == null || commitB == null)
                throw new ArgumentNullException("Debes seleccionar dos commits válidos.");

            Dictionary<string, int> distA = ObtenerDistancias(commitA);
            Dictionary<string, int> distB = ObtenerDistancias(commitB);

            Commit mejor = null;
            int mejorMax = int.MaxValue;
            int mejorSuma = int.MaxValue;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== TRAZA DOBLE BFS ===");
            sb.AppendLine("Origen A: " + commitA.Id + " | Origen B: " + commitB.Id);
            sb.AppendLine("Candidatos compartidos:");

            foreach (string id in distA.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase))
            {
                int dB;
                if (!distB.TryGetValue(id, out dB))
                    continue;

                int dA = distA[id];
                int maximo = Math.Max(dA, dB);
                int suma = dA + dB;

                sb.AppendLine(" - " + id + ": distA=" + dA + ", distB=" + dB + ", max=" + maximo + ", suma=" + suma);

                bool esMejor =
                    maximo < mejorMax ||
                    (maximo == mejorMax && suma < mejorSuma) ||
                    (maximo == mejorMax && suma == mejorSuma &&
                     (mejor == null || string.Compare(id, mejor.Id, StringComparison.OrdinalIgnoreCase) < 0));

                if (esMejor)
                {
                    Commit candidato;
                    if (repo.Commits.TryGetValue(id, out candidato))
                    {
                        mejor = candidato;
                        mejorMax = maximo;
                        mejorSuma = suma;
                    }
                }
            }

            sb.AppendLine(mejor != null
                ? "Ganador: " + mejor.Id + " (max=" + mejorMax + ", suma=" + mejorSuma + ")"
                : "Sin ancestro común.");

            return new ResultadoAncestroDetalle
            {
                Ancestro = mejor,
                DistanciasA = distA,
                DistanciasB = distB,
                TrazaExplicativa = sb.ToString()
            };
        }
    }
}
