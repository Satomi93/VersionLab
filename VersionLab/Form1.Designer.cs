using System.Drawing;
using System.Windows.Forms;

namespace VersionLab
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.flpAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNuevoRep = new System.Windows.Forms.Button();
            this.btnNuevoCom = new System.Windows.Forms.Button();
            this.btnNuevaRama = new System.Windows.Forms.Button();
            this.btnCamRama = new System.Windows.Forms.Button();
            this.btnMerge = new System.Windows.Forms.Button();
            this.btnHistorial = new System.Windows.Forms.Button();
            this.pnlAncestro = new System.Windows.Forms.Panel();
            this.btnVerTraza = new System.Windows.Forms.Button();
            this.lblResultadoAncestro = new System.Windows.Forms.Label();
            this.btnBuscarAnc = new System.Windows.Forms.Button();
            this.cmbCommitB = new System.Windows.Forms.ComboBox();
            this.cmbCommitA = new System.Windows.Forms.ComboBox();
            this.lblB = new System.Windows.Forms.Label();
            this.lblA = new System.Windows.Forms.Label();
            this.lblTituloAnc = new System.Windows.Forms.Label();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.rtbDetalle = new System.Windows.Forms.RichTextBox();
            this.lblDetalleTitulo = new System.Windows.Forms.Label();
            this.canvas = new VersionLab.Controls.GraphCanvasPanel();
            this.pnlTop.SuspendLayout();
            this.flpAcciones.SuspendLayout();
            this.pnlAncestro.SuspendLayout();
            this.pnlDetalle.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.pnlTop.Controls.Add(this.lblEstado);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.pnlTop.Size = new System.Drawing.Size(1164, 42);
            this.pnlTop.TabIndex = 0;
            // 
            // lblEstado
            // 
            this.lblEstado.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstado.Location = new System.Drawing.Point(12, 10);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(0, 19);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpAcciones
            // 
            this.flpAcciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(232)))), ((int)(((byte)(255)))));
            this.flpAcciones.Controls.Add(this.btnNuevoRep);
            this.flpAcciones.Controls.Add(this.btnNuevoCom);
            this.flpAcciones.Controls.Add(this.btnNuevaRama);
            this.flpAcciones.Controls.Add(this.btnCamRama);
            this.flpAcciones.Controls.Add(this.btnMerge);
            this.flpAcciones.Controls.Add(this.btnHistorial);
            this.flpAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAcciones.Location = new System.Drawing.Point(0, 42);
            this.flpAcciones.Name = "flpAcciones";
            this.flpAcciones.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);
            this.flpAcciones.Size = new System.Drawing.Size(1164, 48);
            this.flpAcciones.TabIndex = 1;
            // 
            // btnNuevoRep
            // 
            this.btnNuevoRep.BackColor = System.Drawing.Color.White;
            this.btnNuevoRep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoRep.Location = new System.Drawing.Point(10, 8);
            this.btnNuevoRep.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNuevoRep.Name = "btnNuevoRep";
            this.btnNuevoRep.Size = new System.Drawing.Size(135, 30);
            this.btnNuevoRep.TabIndex = 0;
            this.btnNuevoRep.Text = "Nuevo Repositorio";
            this.btnNuevoRep.UseVisualStyleBackColor = false;
            this.btnNuevoRep.Click += new System.EventHandler(this.AccionNuevoRepositorio);
            // 
            // btnNuevoCom
            // 
            this.btnNuevoCom.BackColor = System.Drawing.Color.White;
            this.btnNuevoCom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoCom.Location = new System.Drawing.Point(153, 8);
            this.btnNuevoCom.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNuevoCom.Name = "btnNuevoCom";
            this.btnNuevoCom.Size = new System.Drawing.Size(135, 30);
            this.btnNuevoCom.TabIndex = 1;
            this.btnNuevoCom.Text = "Nuevo Commit";
            this.btnNuevoCom.UseVisualStyleBackColor = false;
            this.btnNuevoCom.Click += new System.EventHandler(this.AccionNuevoCommit);
            // 
            // btnNuevaRama
            // 
            this.btnNuevaRama.BackColor = System.Drawing.Color.White;
            this.btnNuevaRama.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevaRama.Location = new System.Drawing.Point(296, 8);
            this.btnNuevaRama.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNuevaRama.Name = "btnNuevaRama";
            this.btnNuevaRama.Size = new System.Drawing.Size(135, 30);
            this.btnNuevaRama.TabIndex = 2;
            this.btnNuevaRama.Text = "Nueva Rama";
            this.btnNuevaRama.UseVisualStyleBackColor = false;
            this.btnNuevaRama.Click += new System.EventHandler(this.AccionNuevaRama);
            // 
            // btnCamRama
            // 
            this.btnCamRama.BackColor = System.Drawing.Color.White;
            this.btnCamRama.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCamRama.Location = new System.Drawing.Point(439, 8);
            this.btnCamRama.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCamRama.Name = "btnCamRama";
            this.btnCamRama.Size = new System.Drawing.Size(135, 30);
            this.btnCamRama.TabIndex = 3;
            this.btnCamRama.Text = "Cambiar Rama";
            this.btnCamRama.UseVisualStyleBackColor = false;
            this.btnCamRama.Click += new System.EventHandler(this.AccionCambiarRama);
            // 
            // btnMerge
            // 
            this.btnMerge.BackColor = System.Drawing.Color.White;
            this.btnMerge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMerge.Location = new System.Drawing.Point(582, 8);
            this.btnMerge.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnMerge.Name = "btnMerge";
            this.btnMerge.Size = new System.Drawing.Size(135, 30);
            this.btnMerge.TabIndex = 4;
            this.btnMerge.Text = "Realizar Merge";
            this.btnMerge.UseVisualStyleBackColor = false;
            this.btnMerge.Click += new System.EventHandler(this.AccionRealizarMerge);
            // 
            // btnHistorial
            // 
            this.btnHistorial.BackColor = System.Drawing.Color.White;
            this.btnHistorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistorial.Location = new System.Drawing.Point(725, 8);
            this.btnHistorial.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnHistorial.Name = "btnHistorial";
            this.btnHistorial.Size = new System.Drawing.Size(135, 30);
            this.btnHistorial.TabIndex = 5;
            this.btnHistorial.Text = "Ver Historial";
            this.btnHistorial.UseVisualStyleBackColor = false;
            this.btnHistorial.MouseCaptureChanged += new System.EventHandler(this.AccionVerHistorial);
            // 
            // pnlAncestro
            // 
            this.pnlAncestro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.pnlAncestro.Controls.Add(this.btnVerTraza);
            this.pnlAncestro.Controls.Add(this.lblResultadoAncestro);
            this.pnlAncestro.Controls.Add(this.btnBuscarAnc);
            this.pnlAncestro.Controls.Add(this.cmbCommitB);
            this.pnlAncestro.Controls.Add(this.cmbCommitA);
            this.pnlAncestro.Controls.Add(this.lblB);
            this.pnlAncestro.Controls.Add(this.lblA);
            this.pnlAncestro.Controls.Add(this.lblTituloAnc);
            this.pnlAncestro.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAncestro.Location = new System.Drawing.Point(0, 629);
            this.pnlAncestro.Name = "pnlAncestro";
            this.pnlAncestro.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlAncestro.Size = new System.Drawing.Size(1164, 92);
            this.pnlAncestro.TabIndex = 2;
            // 
            // btnVerTraza
            // 
            this.btnVerTraza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.btnVerTraza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerTraza.Location = new System.Drawing.Point(1012, 36);
            this.btnVerTraza.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnVerTraza.Name = "btnVerTraza";
            this.btnVerTraza.Size = new System.Drawing.Size(135, 30);
            this.btnVerTraza.TabIndex = 10;
            this.btnVerTraza.Text = "Ver traza BFS";
            this.btnVerTraza.UseVisualStyleBackColor = false;
            this.btnVerTraza.Visible = false;
            this.btnVerTraza.Click += new System.EventHandler(this.MostrarVentanaTrazaBfs);
            // 
            // lblResultadoAncestro
            // 
            this.lblResultadoAncestro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultadoAncestro.Location = new System.Drawing.Point(600, 41);
            this.lblResultadoAncestro.Name = "lblResultadoAncestro";
            this.lblResultadoAncestro.Size = new System.Drawing.Size(409, 21);
            this.lblResultadoAncestro.TabIndex = 9;
            this.lblResultadoAncestro.Text = "Resultado: -";
            // 
            // btnBuscarAnc
            // 
            this.btnBuscarAnc.BackColor = System.Drawing.Color.White;
            this.btnBuscarAnc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarAnc.Location = new System.Drawing.Point(454, 36);
            this.btnBuscarAnc.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnBuscarAnc.Name = "btnBuscarAnc";
            this.btnBuscarAnc.Size = new System.Drawing.Size(135, 30);
            this.btnBuscarAnc.TabIndex = 8;
            this.btnBuscarAnc.Text = "Buscar";
            this.btnBuscarAnc.UseVisualStyleBackColor = false;
            this.btnBuscarAnc.Click += new System.EventHandler(this.AccionBuscarAncestro);
            // 
            // cmbCommitB
            // 
            this.cmbCommitB.FormattingEnabled = true;
            this.cmbCommitB.Location = new System.Drawing.Point(299, 41);
            this.cmbCommitB.Name = "cmbCommitB";
            this.cmbCommitB.Size = new System.Drawing.Size(140, 21);
            this.cmbCommitB.TabIndex = 7;
            // 
            // cmbCommitA
            // 
            this.cmbCommitA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCommitA.FormattingEnabled = true;
            this.cmbCommitA.Location = new System.Drawing.Point(79, 41);
            this.cmbCommitA.Name = "cmbCommitA";
            this.cmbCommitA.Size = new System.Drawing.Size(140, 21);
            this.cmbCommitA.TabIndex = 6;
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(233, 45);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(54, 13);
            this.lblB.TabIndex = 5;
            this.lblB.Text = "Commit B:";
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(13, 45);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(54, 13);
            this.lblA.TabIndex = 4;
            this.lblA.Text = "Commit A:";
            // 
            // lblTituloAnc
            // 
            this.lblTituloAnc.AutoSize = true;
            this.lblTituloAnc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloAnc.Location = new System.Drawing.Point(12, 6);
            this.lblTituloAnc.Name = "lblTituloAnc";
            this.lblTituloAnc.Size = new System.Drawing.Size(166, 15);
            this.lblTituloAnc.TabIndex = 3;
            this.lblTituloAnc.Text = "BUSCAR ANCESTRO COMÚN";
            // 
            // pnlDetalle
            // 
            this.pnlDetalle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlDetalle.Controls.Add(this.rtbDetalle);
            this.pnlDetalle.Controls.Add(this.lblDetalleTitulo);
            this.pnlDetalle.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDetalle.Location = new System.Drawing.Point(864, 90);
            this.pnlDetalle.Name = "pnlDetalle";
            this.pnlDetalle.Padding = new System.Windows.Forms.Padding(10);
            this.pnlDetalle.Size = new System.Drawing.Size(300, 539);
            this.pnlDetalle.TabIndex = 3;
            // 
            // rtbDetalle
            // 
            this.rtbDetalle.BackColor = System.Drawing.Color.White;
            this.rtbDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbDetalle.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.rtbDetalle.Location = new System.Drawing.Point(10, 27);
            this.rtbDetalle.Name = "rtbDetalle";
            this.rtbDetalle.ReadOnly = true;
            this.rtbDetalle.Size = new System.Drawing.Size(280, 502);
            this.rtbDetalle.TabIndex = 1;
            this.rtbDetalle.Text = "";
            // 
            // lblDetalleTitulo
            // 
            this.lblDetalleTitulo.AutoSize = true;
            this.lblDetalleTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetalleTitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetalleTitulo.Location = new System.Drawing.Point(10, 10);
            this.lblDetalleTitulo.Name = "lblDetalleTitulo";
            this.lblDetalleTitulo.Size = new System.Drawing.Size(148, 17);
            this.lblDetalleTitulo.TabIndex = 0;
            this.lblDetalleTitulo.Text = "DETALLE DEL COMMIT";
            // 
            // canvas
            // 
            this.canvas.AncestroResaltado = null;
            this.canvas.AutoScroll = true;
            this.canvas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.canvas.CommitSeleccionado = null;
            this.canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvas.Location = new System.Drawing.Point(0, 90);
            this.canvas.Name = "canvas";
            this.canvas.Repositorio = null;
            this.canvas.Size = new System.Drawing.Size(864, 539);
            this.canvas.TabIndex = 4;
            this.canvas.CommitClickeado += new System.Action<VersionLab.Models.Commit>(this.MostrarDetalleCommit);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1164, 721);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.pnlDetalle);
            this.Controls.Add(this.pnlAncestro);
            this.Controls.Add(this.flpAcciones);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(980, 650);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VERSIONLAB - Simulador Educativo de Control de Versiones";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.flpAcciones.ResumeLayout(false);
            this.pnlAncestro.ResumeLayout(false);
            this.pnlAncestro.PerformLayout();
            this.pnlDetalle.ResumeLayout(false);
            this.pnlDetalle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private Label lblEstado;
        private FlowLayoutPanel flpAcciones;
        private Button btnNuevoRep;
        private Button btnNuevoCom;
        private Button btnNuevaRama;
        private Button btnCamRama;
        private Button btnMerge;
        private Button btnHistorial;
        private Panel pnlAncestro;
        private Label lblTituloAnc;
        private Label lblB;
        private Label lblA;
        private ComboBox cmbCommitA;
        private ComboBox cmbCommitB;
        private Button btnBuscarAnc;
        private Label lblResultadoAncestro;
        private Panel pnlDetalle;
        private Label lblDetalleTitulo;
        private RichTextBox rtbDetalle;
        private Controls.GraphCanvasPanel canvas;
        private Button btnVerTraza;
    }
}

