using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VersionLab.Models;

namespace VersionLab.Controls
{
    internal class GraphCanvasPanel : Panel
    {
        private readonly Dictionary<string, PointF> _posiciones =
            new Dictionary<string, PointF>(StringComparer.OrdinalIgnoreCase);

        private const float RadioNodo = 28f;

        public Repositorio Repositorio { get; set; }
        public Commit CommitSeleccionado { get; set; }
        public Commit AncestroResaltado { get; set; }

        public event Action<Commit> CommitClickeado;

        public GraphCanvasPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.FromArgb(255, 250, 240);
            AutoScroll = true;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (Repositorio == null) return;

            PointF clickMundo = new PointF(e.X - AutoScrollPosition.X, e.Y - AutoScrollPosition.Y);

            foreach (KeyValuePair<string, PointF> kvp in _posiciones)
            {
                float dx = clickMundo.X - kvp.Value.X;
                float dy = clickMundo.Y - kvp.Value.Y;
                if (dx * dx + dy * dy <= RadioNodo * RadioNodo)
                {
                    Commit commit;
                    if (Repositorio.Commits.TryGetValue(kvp.Key, out commit))
                    {
                        CommitSeleccionado = commit;
                        Invalidate();
                        CommitClickeado?.Invoke(commit);
                    }
                    break;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            _posiciones.Clear();

            if (Repositorio == null || Repositorio.Commits.Count == 0)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);

            CalcularPosicionesDAG();

            using (Pen penNormal = new Pen(Color.FromArgb(110, 120, 135), 2f))
            using (Pen penMerge = new Pen(Color.FromArgb(142, 68, 173), 2.2f) { DashStyle = DashStyle.Dash })
            using (Font fontEdge = new Font("Segoe UI", 8f, FontStyle.Regular))
            {
                foreach (Commit commit in Repositorio.Commits.Values)
                {
                    PointF pHijo;
                    if (!_posiciones.TryGetValue(commit.Id, out pHijo)) continue;

                    for (int i = 0; i < commit.Padres.Count; i++)
                    {
                        Commit padre = commit.Padres[i];
                        PointF pPadre;
                        if (!_posiciones.TryGetValue(padre.Id, out pPadre)) continue;

                        Pen lapiz = commit.EsMerge() ? penMerge : penNormal;
                        g.DrawLine(lapiz, pHijo, pPadre);

                        string etiqueta = commit.EsMerge() ? "padre " + (i + 1) : "padre";
                        float mx = (pHijo.X + pPadre.X) / 2f;
                        float my = (pHijo.Y + pPadre.Y) / 2f - 12f;
                        g.DrawString(etiqueta, fontEdge, Brushes.DimGray, mx - 18f, my);
                    }
                }
            }

            using (Font fontNodo = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Pen penSeleccion = new Pen(Color.FromArgb(30, 30, 30), 3f))
            using (Pen penAncestro = new Pen(Color.FromArgb(217, 119, 6), 3.5f))
            {
                foreach (Commit commit in Repositorio.Commits.Values)
                {
                    PointF centro;
                    if (!_posiciones.TryGetValue(commit.Id, out centro)) continue;

                    Color relleno = ObtenerColorCommit(commit.Tipo);
                    RectangleF rect = new RectangleF(
                        centro.X - RadioNodo,
                        centro.Y - RadioNodo,
                        RadioNodo * 2,
                        RadioNodo * 2
                    );

                    using (SolidBrush brush = new SolidBrush(relleno))
                    {
                        g.FillEllipse(brush, rect);
                    }

                    Pen borde = (AncestroResaltado != null && AncestroResaltado.Id == commit.Id)
                        ? penAncestro
                        : (CommitSeleccionado != null && CommitSeleccionado.Id == commit.Id)
                            ? penSeleccion
                            : Pens.SlateGray;

                    g.DrawEllipse(borde, rect);

                    SizeF textoSize = g.MeasureString(commit.Id, fontNodo);
                    g.DrawString(
                        commit.Id,
                        fontNodo,
                        Brushes.Black,
                        centro.X - textoSize.Width / 2f,
                        centro.Y - textoSize.Height / 2f
                    );
                }
            }

            using (Font fontRama = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            {
                var ramasPorCommit = Repositorio.Ramas.Values
                    .GroupBy(r => r.CommitActual.Id, StringComparer.OrdinalIgnoreCase);

                foreach (var grupo in ramasPorCommit)
                {
                    PointF centro;
                    if (!_posiciones.TryGetValue(grupo.Key, out centro)) continue;

                    float offsetY = centro.Y + RadioNodo + 8f;
                    foreach (Rama rama in grupo)
                    {
                        bool esActiva = ReferenceEquals(rama, Repositorio.RamaActual);
                        string label = esActiva ? "★ " + rama.Nombre : rama.Nombre;
                        SizeF sz = g.MeasureString(label, fontRama);

                        RectangleF tagRect = new RectangleF(
                            centro.X - sz.Width / 2f - 6f,
                            offsetY,
                            sz.Width + 12f,
                            sz.Height + 4f
                        );

                        Color tagColor = esActiva
                            ? Color.FromArgb(254, 243, 199)
                            : Color.FromArgb(226, 232, 240);

                        using (SolidBrush tagBrush = new SolidBrush(tagColor))
                        {
                            g.FillRectangle(tagBrush, tagRect);
                        }
                        g.DrawRectangle(Pens.DarkSlateGray, tagRect.X, tagRect.Y, tagRect.Width, tagRect.Height);
                        g.DrawString(label, fontRama, Brushes.Black, tagRect.X + 6f, tagRect.Y + 2f);

                        offsetY += tagRect.Height + 4f;
                    }
                }
            }
        }

        private static Color ObtenerColorCommit(TipoCommit tipo)
        {
            switch (tipo)
            {
                case TipoCommit.Inicial:
                    return Color.FromArgb(191, 219, 254);
                case TipoCommit.Normal:
                    return Color.FromArgb(209, 250, 229);
                case TipoCommit.Merge:
                    return Color.FromArgb(233, 213, 255);
                default:
                    return Color.LightGray;
            }
        }

        private void CalcularPosicionesDAG()
        {
            if (Repositorio == null) return;

            Dictionary<string, int> profundidad = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            int ObtenerProfundidad(Commit c)
            {
                int p;
                if (profundidad.TryGetValue(c.Id, out p)) return p;
                if (c.Padres.Count == 0)
                {
                    profundidad[c.Id] = 0;
                    return 0;
                }
                int maxPadre = c.Padres.Max(ObtenerProfundidad);
                profundidad[c.Id] = maxPadre + 1;
                return maxPadre + 1;
            }

            foreach (Commit c in Repositorio.Commits.Values)
                ObtenerProfundidad(c);

            var porColumna = Repositorio.Commits.Values
                .GroupBy(ObtenerProfundidad)
                .OrderBy(g => g.Key)
                .ToList();

            float margenX = 80f;
            float separacionX = 135f;
            float separacionY = 120f;
            float baseY = 110f;

            int maxFilas = porColumna.Count > 0 ? porColumna.Max(g => g.Count()) : 1;

            foreach (var col in porColumna)
            {
                int idxCol = col.Key;
                List<Commit> commitsCol = col.OrderBy(c => c.Id, StringComparer.OrdinalIgnoreCase).ToList();

                for (int fila = 0; fila < commitsCol.Count; fila++)
                {
                    float x = margenX + idxCol * separacionX;
                    float y = baseY + fila * separacionY;
                    _posiciones[commitsCol[fila].Id] = new PointF(x, y);
                }
            }

            int anchoTotal = (int)(margenX * 2 + Math.Max(1, porColumna.Count) * separacionX);
            int altoTotal = (int)(baseY + Math.Max(1, maxFilas) * separacionY + 60);
            AutoScrollMinSize = new Size(anchoTotal, altoTotal);
        }
    }
}
