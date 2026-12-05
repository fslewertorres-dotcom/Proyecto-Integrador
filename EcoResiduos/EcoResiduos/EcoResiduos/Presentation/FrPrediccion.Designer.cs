namespace EcoResiduos.Presentation
{
    partial class FrPrediccion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblInstruccion = new Label();
            cbContenedor = new ComboBox();
            btnPredecir = new Button();
            pnlResultado = new Panel();
            lblResultadoTitulo = new Label();
            lblResultadoValor = new Label();
            lblResultadoFecha = new Label();
            lblComparacion = new Label();
            pnlNivel = new Panel();
            lblNivelTitulo = new Label();
            pnlNivelBarra = new Panel();
            pnlNivelRelleno = new Panel();
            lblNivelTexto = new Label();
            lblExplicacion = new Label();
            pnlGrafico = new Panel();
            graficoNivel = new GraficoNivel();
            pnlEncabezado.SuspendLayout();
            pnlResultado.SuspendLayout();
            pnlNivel.SuspendLayout();
            pnlNivelBarra.SuspendLayout();
            pnlNivelRelleno.SuspendLayout();
            pnlGrafico.SuspendLayout();
            SuspendLayout();
            //
            // pnlEncabezado
            //
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.BackColor = Color.FromArgb(30, 86, 49);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Size = new Size(1000, 64);
            pnlEncabezado.Name = "pnlEncabezado";
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 8);
            lblTitulo.Text = "Predicción de llenado";
            lblTitulo.Name = "lblTitulo";
            //
            // lblSubtitulo
            //
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 230, 210);
            lblSubtitulo.Location = new Point(22, 40);
            lblSubtitulo.Text = "Cuándo se va a llenar cada contenedor";
            lblSubtitulo.Name = "lblSubtitulo";
            //
            // lblInstruccion
            //
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 9.75F);
            lblInstruccion.ForeColor = Color.FromArgb(31, 45, 36);
            lblInstruccion.Location = new Point(34, 82);
            lblInstruccion.Text = "Elija un contenedor para saber cuándo se va a llenar.";
            lblInstruccion.Name = "lblInstruccion";
            //
            // cbContenedor
            //
            cbContenedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cbContenedor.Font = new Font("Segoe UI", 9.75F);
            cbContenedor.Location = new Point(36, 108);
            cbContenedor.Size = new Size(420, 25);
            cbContenedor.Name = "cbContenedor";
            //
            // btnPredecir
            //
            btnPredecir.BackColor = Color.FromArgb(46, 125, 79);
            btnPredecir.ForeColor = Color.White;
            btnPredecir.FlatAppearance.BorderSize = 0;
            btnPredecir.FlatStyle = FlatStyle.Flat;
            btnPredecir.Cursor = Cursors.Hand;
            btnPredecir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnPredecir.Location = new Point(472, 104);
            btnPredecir.Size = new Size(140, 34);
            btnPredecir.Text = "Predecir";
            btnPredecir.UseVisualStyleBackColor = false;
            btnPredecir.Name = "btnPredecir";
            btnPredecir.Click += btnPredecir_Click;
            //
            // pnlResultado
            //
            pnlResultado.Controls.Add(lblResultadoTitulo);
            pnlResultado.Controls.Add(lblResultadoValor);
            pnlResultado.Controls.Add(lblResultadoFecha);
            pnlResultado.Controls.Add(lblComparacion);
            pnlResultado.BackColor = Color.FromArgb(232, 243, 236);
            pnlResultado.Location = new Point(36, 152);
            pnlResultado.Size = new Size(420, 150);
            pnlResultado.Name = "pnlResultado";
            //
            // lblResultadoTitulo
            //
            lblResultadoTitulo.AutoSize = true;
            lblResultadoTitulo.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblResultadoTitulo.ForeColor = Color.FromArgb(107, 123, 113);
            lblResultadoTitulo.Location = new Point(16, 12);
            lblResultadoTitulo.Text = "SE LLENA EN";
            lblResultadoTitulo.Name = "lblResultadoTitulo";
            //
            // lblResultadoValor
            //
            lblResultadoValor.AutoSize = true;
            lblResultadoValor.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblResultadoValor.ForeColor = Color.FromArgb(30, 86, 49);
            lblResultadoValor.Location = new Point(14, 30);
            lblResultadoValor.Text = "—";
            lblResultadoValor.Name = "lblResultadoValor";
            //
            // lblResultadoFecha
            //
            lblResultadoFecha.Font = new Font("Segoe UI", 9.75F);
            lblResultadoFecha.ForeColor = Color.FromArgb(31, 45, 36);
            lblResultadoFecha.Location = new Point(16, 80);
            lblResultadoFecha.Size = new Size(390, 20);
            lblResultadoFecha.Text = "";
            lblResultadoFecha.Name = "lblResultadoFecha";
            //
            // lblComparacion
            //
            lblComparacion.Font = new Font("Segoe UI", 8.25F);
            lblComparacion.ForeColor = Color.FromArgb(107, 123, 113);
            lblComparacion.Location = new Point(16, 106);
            lblComparacion.Size = new Size(390, 36);
            lblComparacion.Text = "";
            lblComparacion.Name = "lblComparacion";
            //
            // pnlNivel
            //
            pnlNivel.Controls.Add(lblNivelTitulo);
            pnlNivel.Controls.Add(pnlNivelBarra);
            pnlNivel.Controls.Add(lblNivelTexto);
            pnlNivel.Controls.Add(lblExplicacion);
            pnlNivel.BackColor = Color.White;
            pnlNivel.Location = new Point(36, 314);
            pnlNivel.Size = new Size(420, 170);
            pnlNivel.Name = "pnlNivel";
            //
            // lblNivelTitulo
            //
            lblNivelTitulo.AutoSize = true;
            lblNivelTitulo.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblNivelTitulo.ForeColor = Color.FromArgb(107, 123, 113);
            lblNivelTitulo.Location = new Point(16, 12);
            lblNivelTitulo.Text = "NIVEL ACTUAL";
            lblNivelTitulo.Name = "lblNivelTitulo";
            //
            // pnlNivelBarra
            //
            pnlNivelBarra.Controls.Add(pnlNivelRelleno);
            pnlNivelBarra.BackColor = Color.FromArgb(222, 230, 224);
            pnlNivelBarra.Location = new Point(16, 36);
            pnlNivelBarra.Size = new Size(388, 24);
            pnlNivelBarra.Name = "pnlNivelBarra";
            //
            // pnlNivelRelleno
            //
            pnlNivelRelleno.BackColor = Color.FromArgb(46, 125, 79);
            pnlNivelRelleno.Location = new Point(0, 0);
            pnlNivelRelleno.Size = new Size(0, 24);
            pnlNivelRelleno.Name = "pnlNivelRelleno";
            //
            // lblNivelTexto
            //
            lblNivelTexto.Font = new Font("Segoe UI", 9.75F);
            lblNivelTexto.ForeColor = Color.FromArgb(31, 45, 36);
            lblNivelTexto.Location = new Point(16, 66);
            lblNivelTexto.Size = new Size(388, 20);
            lblNivelTexto.Text = "";
            lblNivelTexto.Name = "lblNivelTexto";
            //
            // lblExplicacion
            //
            lblExplicacion.Font = new Font("Segoe UI", 8.25F);
            lblExplicacion.ForeColor = Color.FromArgb(107, 123, 113);
            lblExplicacion.Location = new Point(16, 98);
            lblExplicacion.Size = new Size(388, 60);
            lblExplicacion.Text = "¿Cómo se calcula? Se suma hora a hora la basura que cae en el contenedor (una integral), porque en las horas pico se llena más rápido.";
            lblExplicacion.Name = "lblExplicacion";
            //
            // pnlGrafico
            //
            pnlGrafico.Controls.Add(graficoNivel);
            pnlGrafico.BackColor = Color.White;
            pnlGrafico.Location = new Point(472, 148);
            pnlGrafico.Size = new Size(492, 336);
            pnlGrafico.Name = "pnlGrafico";
            //
            // graficoNivel
            //
            graficoNivel.BackColor = Color.White;
            graficoNivel.Dock = DockStyle.Fill;
            graficoNivel.Location = new Point(0, 0);
            graficoNivel.Size = new Size(492, 336);
            graficoNivel.Name = "graficoNivel";
            //
            // FrPrediccion
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 243);
            ClientSize = new Size(1000, 520);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Text = "Predicción de llenado";
            Controls.Add(pnlEncabezado);
            Controls.Add(lblInstruccion);
            Controls.Add(cbContenedor);
            Controls.Add(btnPredecir);
            Controls.Add(pnlResultado);
            Controls.Add(pnlNivel);
            Controls.Add(pnlGrafico);
            Name = "FrPrediccion";
            pnlGrafico.ResumeLayout(false);
            pnlGrafico.PerformLayout();
            pnlNivelRelleno.ResumeLayout(false);
            pnlNivelRelleno.PerformLayout();
            pnlNivelBarra.ResumeLayout(false);
            pnlNivelBarra.PerformLayout();
            pnlNivel.ResumeLayout(false);
            pnlNivel.PerformLayout();
            pnlResultado.ResumeLayout(false);
            pnlResultado.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblInstruccion;
        private ComboBox cbContenedor;
        private Button btnPredecir;
        private Panel pnlResultado;
        private Label lblResultadoTitulo;
        private Label lblResultadoValor;
        private Label lblResultadoFecha;
        private Label lblComparacion;
        private Panel pnlNivel;
        private Label lblNivelTitulo;
        private Panel pnlNivelBarra;
        private Panel pnlNivelRelleno;
        private Label lblNivelTexto;
        private Label lblExplicacion;
        private Panel pnlGrafico;
        private GraficoNivel graficoNivel;
    }
}
