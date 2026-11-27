using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VersionLab.Controls;
using VersionLab.Models;
using VersionLab.Services;

namespace VersionLab
{
    public partial class Form1 : Form
    {
        private readonly GestorVersiones _gestor = new GestorVersiones();
        private string _ultimaTrazaBfs;

        public Form1()
        {
            InitializeComponent();
        }

        private void AccionNuevoRepositorio(object sender, EventArgs e)
        {
            string nombre = PedirSeleccion("Nuevo Repositorio", "Nombre del repositorio:", null, "SimuladorGit");
            if (string.IsNullOrWhiteSpace(nombre)) return;

            EjecutarSegura(() =>
            {
                Repositorio repo = _gestor.CrearRepositorio(nombre);
                canvas.AncestroResaltado = null;
                lblResultadoAncestro.Text = "Resultado: -";
                RefrescarTodo(repo.RamaActual.CommitActual);
            });
        }

        private void AccionNuevoCommit(object sender, EventArgs e)
        {
            string mensaje = PedirSeleccion("Nuevo Commit", "Mensaje del commit:", null, "Ajuste de lógica");
            if (string.IsNullOrWhiteSpace(mensaje)) return;

            EjecutarSegura(() =>
            {
                Commit creado = _gestor.CrearCommit(mensaje);
                RefrescarTodo(creado);
            });
        }

        private void AccionNuevaRama(object sender, EventArgs e)
        {
            Repositorio repo = _gestor.RepositorioActual;
            string nombre = PedirSeleccion("Nueva Rama", "Nombre de la nueva rama:", null, "nueva-interfaz");
            if (string.IsNullOrWhiteSpace(nombre)) return;

            string baseSugerido = canvas.CommitSeleccionado != null
                ? canvas.CommitSeleccionado.Id
                : repo.RamaActual.CommitActual.Id;

            List<string> commitsDisponibles = repo.Commits.Keys
                .OrderBy(k => k, StringComparer.OrdinalIgnoreCase)
                .ToList();

            string desdeId = PedirSeleccion(
                "Commit Base",
                "Selecciona el commit desde donde parte la rama:",
                commitsDisponibles,
                baseSugerido
            );
            if (string.IsNullOrWhiteSpace(desdeId)) return;

            EjecutarSegura(() =>
            {
                Rama rama = _gestor.CrearRama(nombre, desdeId);
                RefrescarTodo(rama.CommitActual);
            });
        }

        private void AccionCambiarRama(object sender, EventArgs e)
        {
            Repositorio repo = _gestor.RepositorioActual;
            List<string> ramasDisponibles = repo.Ramas.Keys.ToList();

            string nombre = PedirSeleccion(
                "Cambiar Rama",
                "Selecciona la rama activa:",
                ramasDisponibles,
                repo.RamaActual.Nombre
            );
            if (string.IsNullOrWhiteSpace(nombre)) return;

            EjecutarSegura(() =>
            {
                _gestor.CambiarRama(nombre);
                RefrescarTodo(repo.RamaActual.CommitActual);
            });
        }

        private void AccionRealizarMerge(object sender, EventArgs e)
        {
            Repositorio repo = _gestor.RepositorioActual;
            List<string> ramasDisponibles = repo.Ramas.Keys.ToList();

            string origen = PedirSeleccion(
                "Merge - Rama Origen",
                "Selecciona la rama ORIGEN:",
                ramasDisponibles
            );
            if (string.IsNullOrWhiteSpace(origen)) return;

            string destino = PedirSeleccion(
                "Merge - Rama Destino",
                "Selecciona la rama DESTINO:",
                ramasDisponibles,
                repo.RamaActual.Nombre
            );
            if (string.IsNullOrWhiteSpace(destino)) return;

            EjecutarSegura(() =>
            {
                Commit mergeCommit = _gestor.RealizarMerge(origen, destino);
                RefrescarTodo(mergeCommit);
            });
        }

        private void AccionVerHistorial(object sender, EventArgs e)
        {
            Repositorio repo = _gestor.RepositorioActual;
            List<string> ramasDisponibles = repo.Ramas.Keys.ToList();

            string nombreRama = PedirSeleccion(
                "Consultar Historial",
                "Selecciona una rama:",
                ramasDisponibles,
                repo.RamaActual.Nombre
            );
            if (string.IsNullOrWhiteSpace(nombreRama)) return;

            EjecutarSegura(() =>
            {
                Rama rama;
                if (!repo.Ramas.TryGetValue(nombreRama.Trim(), out rama))
                    throw new KeyNotFoundException("No existe la rama '" + nombreRama + "'.");

                List<Commit> historial = _gestor.ObtenerHistorial(rama);
                string texto = string.Join(
                    Environment.NewLine,
                    historial.Select((c, idx) => (idx + 1) + ". [" + c.Id + "] (" + c.Tipo + ") " + c.Mensaje)
                );

                MessageBox.Show(
                    string.IsNullOrEmpty(texto) ? "Sin commits." : texto,
                    "Historial alcanzable desde '" + rama.Nombre + "'",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        private void AccionBuscarAncestro(object sender, EventArgs e)
        {
            EjecutarSegura(() =>
            {
                string idA = cmbCommitA.SelectedItem as string;
                string idB = cmbCommitB.SelectedItem as string;
                if (string.IsNullOrEmpty(idA) || string.IsNullOrEmpty(idB))
                    throw new InvalidOperationException("Selecciona ambos commits para buscar el ancestro común.");

                Repositorio repo = _gestor.RepositorioActual;
                Commit commitA = repo.Commits[idA];
                Commit commitB = repo.Commits[idB];

                ResultadoAncestroDetalle ancestroComunConTraza = _gestor.BuscarAncestroComunConTraza(commitA, commitB);
                Commit ancestro = ancestroComunConTraza.Ancestro;
                canvas.AncestroResaltado = ancestro;
                canvas.Invalidate();

                lblResultadoAncestro.Text = ancestro == null
                    ? "Resultado: No existe ancestro común"
                    : "Resultado: " + ancestro.Id + " (" + ancestro.Mensaje + ")";

                _ultimaTrazaBfs = ConstruirTextoTraza(commitA, commitB, ancestroComunConTraza);
                btnVerTraza.Visible = true;
            });
        }

        private void RefrescarTodo(Commit commitAEnfocar)
        {
            Repositorio repo = _gestor.RepositorioActual;
            lblEstado.Text = "Repositorio: " + repo.Nombre +
                              "  |  Rama activa: " + repo.RamaActual.Nombre +
                              "  |  Commits: " + repo.Commits.Count;

            string prevA = cmbCommitA.SelectedItem as string;
            string prevB = cmbCommitB.SelectedItem as string;

            string[] ids = repo.Commits.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToArray();
            cmbCommitA.Items.Clear();
            cmbCommitB.Items.Clear();
            cmbCommitA.Items.AddRange(ids);
            cmbCommitB.Items.AddRange(ids);

            if (prevA != null && repo.Commits.ContainsKey(prevA)) cmbCommitA.SelectedItem = prevA;
            else if (ids.Length > 0) cmbCommitA.SelectedIndex = 0;

            if (prevB != null && repo.Commits.ContainsKey(prevB)) cmbCommitB.SelectedItem = prevB;
            else if (ids.Length > 0) cmbCommitB.SelectedIndex = ids.Length - 1;

            canvas.Repositorio = repo;
            if (commitAEnfocar != null)
            {
                canvas.CommitSeleccionado = commitAEnfocar;
                MostrarDetalleCommit(commitAEnfocar);
            }
            canvas.Invalidate();
        }

        private void MostrarDetalleCommit(Commit commit)
        {
            string padresTexto = commit.Padres.Count == 0
                ? "Ninguno (commit inicial)"
                : string.Join(", ", commit.Padres.Select(p => p.Id));

            rtbDetalle.Text =
                "ID:      " + commit.Id + "\n" +
                "Tipo:    " + commit.Tipo + "\n" +
                "Padres:  " + padresTexto + "\n" +
                "Mensaje: " + commit.Mensaje + "\n" +
                "Fecha:   " + commit.FechaCreacion.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void EjecutarSegura(Action accion)
        {
            try
            {
                accion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación de VersionLab", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string PedirSeleccion(string titulo, string etiqueta, IEnumerable<string> opciones, string valorInicial = "")
        {
            List<string> listaOpciones = opciones != null
                ? opciones.Where(o => !string.IsNullOrWhiteSpace(o)).Distinct().ToList()
                : new List<string>();

            bool usarCombo = listaOpciones.Count > 0;

            using (Form form = new Form
            {
                Text = titulo,
                Size = new Size(380, 155),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                Label lbl = new Label
                {
                    Text = etiqueta,
                    Location = new Point(14, 14),
                    Width = 340,
                    Height = 22
                };

                TextBox txt = null;
                ComboBox cmb = null;

                if (usarCombo)
                {
                    cmb = new ComboBox
                    {
                        Location = new Point(14, 42),
                        Width = 336,
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    cmb.Items.AddRange(listaOpciones.Cast<object>().ToArray());

                    if (!string.IsNullOrWhiteSpace(valorInicial))
                    {
                        int idx = cmb.FindStringExact(valorInicial);
                        cmb.SelectedIndex = idx >= 0 ? idx : 0;
                    }
                    else
                    {
                        cmb.SelectedIndex = 0;
                    }
                }
                else
                {
                    txt = new TextBox
                    {
                        Text = valorInicial ?? string.Empty,
                        Location = new Point(14, 42),
                        Width = 336
                    };
                }

                Button btnOk = new Button
                {
                    Text = "Aceptar",
                    DialogResult = DialogResult.OK,
                    Location = new Point(186, 78),
                    Width = 80
                };

                Button btnCancel = new Button
                {
                    Text = "Cancelar",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(270, 78),
                    Width = 80
                };

                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                form.Controls.Add(lbl);
                if (usarCombo)
                    form.Controls.Add(cmb);
                else
                    form.Controls.Add(txt);
                form.Controls.Add(btnOk);
                form.Controls.Add(btnCancel);

                if (form.ShowDialog() != DialogResult.OK)
                    return null;

                return usarCombo ? (cmb.SelectedItem as string) : txt.Text;
            }
        }

        private void MostrarVentanaTrazaBfs(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_ultimaTrazaBfs))
                return;

            using (Form ventanaTraza = new Form
            {
                Text = "Traza del Algoritmo — Doble BFS (Ancestro Común)",
                Size = new Size(560, 380),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.Sizable,
                MinimizeBox = false,
                MaximizeBox = true
            })
            {
                RichTextBox rtb = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    Font = new Font("Consolas", 9.5f),
                    BackColor = Color.FromArgb(248, 250, 252),
                    Text = _ultimaTrazaBfs,
                    Margin = new Padding(10)
                };

                Button btnCerrar = new Button
                {
                    Text = "Cerrar",
                    Dock = DockStyle.Bottom,
                    Height = 36,
                    BackColor = Color.White
                };
                btnCerrar.Click += (s, ev) => ventanaTraza.Close();

                ventanaTraza.Controls.Add(rtb);
                ventanaTraza.Controls.Add(btnCerrar);
                ventanaTraza.ShowDialog(this);
            }
        }

        private static string ConstruirTextoTraza(Commit commitA, Commit commitB, ResultadoAncestroDetalle res)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine("1. RECORRIDO BFS DESDE " + commitA.Id + ":");
            sb.AppendLine("   " + string.Join(" -> ", res.DistanciasA.Select(kv => kv.Key + "(d=" + kv.Value + ")")));
            sb.AppendLine();

            sb.AppendLine("2. RECORRIDO BFS DESDE " + commitB.Id + ":");
            sb.AppendLine("   " + string.Join(" -> ", res.DistanciasB.Select(kv => kv.Key + "(d=" + kv.Value + ")")));
            sb.AppendLine();

            sb.AppendLine("3. CANDIDATOS EN INTERSECCIÓN:");
            var comunes = res.DistanciasA.Keys
                .Where(id => res.DistanciasB.ContainsKey(id))
                .OrderBy(id => id, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (comunes.Count == 0)
            {
                sb.AppendLine("   Sin ancestros compartidos.");
            }
            else
            {
                foreach (string id in comunes)
                {
                    int dA = res.DistanciasA[id];
                    int dB = res.DistanciasB[id];
                    int max = Math.Max(dA, dB);
                    int sum = dA + dB;
                    bool esGanador = res.Ancestro != null &&
                                     string.Equals(id, res.Ancestro.Id, StringComparison.OrdinalIgnoreCase);

                    string marca = esGanador ? "★ " : "  ";
                    sb.AppendLine(marca + id + " | dA=" + dA + " | dB=" + dB + " | max=" + max + " | suma=" + sum);
                }
            }

            sb.AppendLine();
            sb.AppendLine(res.Ancestro != null
                ? "GANADOR: " + res.Ancestro.Id + " (menor max, luego menor suma, luego menor ID)"
                : "RESULTADO: No existe ancestro común.");

            return sb.ToString();
        }
    }
}
