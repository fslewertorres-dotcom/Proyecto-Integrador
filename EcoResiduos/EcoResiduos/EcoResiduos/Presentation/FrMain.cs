using EcoResiduos.Domain;
using EcoResiduos.Infraestructure;
using EcoResiduos.Tools;

namespace EcoResiduos.Presentation
{
    public partial class FrMain : Form
    {
        private MdiClient? _areaHijos;

        public FrMain()
        {
            InitializeComponent();
            Tema.EstilizarMenu(menuPrincipal);
            Tema.EstilizarBarraEstado(estado);
            PrepararFondo();
            AplicarPermisos();
            ActualizarEstado();
        }

        public bool VolverAlLogin { get; private set; }

        private void PrepararFondo()
        {
            foreach (Control control in Controls)
            {
                if (control is MdiClient)
                {
                    MdiClient area = (MdiClient)control;
                    _areaHijos = area;
                    area.BackColor = Color.White;
                    area.Paint += AreaHijos_Paint;
                    area.Resize += AreaHijos_Resize;
                }
            }
        }

        private void AreaHijos_Resize(object? sender, EventArgs e)
        {
            if (_areaHijos != null) _areaHijos.Invalidate();
        }

        private void AreaHijos_Paint(object? sender, PaintEventArgs e)
        {
            if (_areaHijos == null) return;
            Graphics g = e.Graphics;
            Rectangle todo = _areaHijos.ClientRectangle;

            using (Font icono = new Font("Segoe UI Symbol", 48F))
            using (Font titulo = new Font("Segoe UI", 26F, FontStyle.Bold))
            {
                float altoBloque = g.MeasureString("♻", icono).Height + g.MeasureString("EcoResiduos", titulo).Height;
                float y = (todo.Height - altoBloque) / 2;

                y = DibujarCentrado(g, "♻", icono, Tema.Verde, todo.Width, y);
                DibujarCentrado(g, "EcoResiduos", titulo, Tema.VerdeOscuro, todo.Width, y);
            }
        }

        private static float DibujarCentrado(Graphics g, string texto, Font fuente, Color color, int anchoArea, float y)
        {
            SizeF tamano = g.MeasureString(texto, fuente);
            using (SolidBrush pincel = new SolidBrush(color))
            {
                g.DrawString(texto, fuente, pincel, (anchoArea - tamano.Width) / 2, y);
            }
            return y + tamano.Height;
        }

        private void AplicarPermisos()
        {
            Usuario? usuario = Sesion.UsuarioActual;
            if (usuario == null) throw new InvalidOperationException("No hay una sesión iniciada.");
            mnuConfiguracion.Visible = usuario.PuedeConfigurar;
            mnuAnalisis.Visible = usuario.PuedeVerAnalisis;
            Text = $"EcoResiduos — {usuario}";
        }

        public void ActualizarEstado()
        {
            DateTime reloj = Contexto.Instancia.Reloj;
            lblUsuario.Text = $"Usuario: {Sesion.UsuarioActual}";
            lblReloj.Text = $"   Reloj de simulación: {Formato.Nombre(reloj.DayOfWeek)} {reloj:dd/MM/yyyy HH:mm}";
        }

        private void mnuPuntos_Click(object? sender, EventArgs e) { Tool.openForm<FrPuntos>(this); }
        private void mnuContenedores_Click(object? sender, EventArgs e) { Tool.openForm<FrContenedores>(this); }
        private void mnuVias_Click(object? sender, EventArgs e) { Tool.openForm<FrVias>(this); }
        private void mnuUsuarios_Click(object? sender, EventArgs e) { Tool.openForm<FrUsuarios>(this); }
        private void mnuMapa_Click(object? sender, EventArgs e) { Tool.openForm<FrMapa>(this); }
        private void mnuHistorico_Click(object? sender, EventArgs e) { Tool.openForm<FrHistorico>(this); }
        private void mnuPrediccion_Click(object? sender, EventArgs e) { Tool.openForm<FrPrediccion>(this); }

        private async void mnuGuardarTodo_Click(object? sender, EventArgs e)
        {
            try
            {
                await Tool.MostrarProgresoAsync(estado, "Guardando...", Contexto.Instancia.GuardarTodoAsync);
                MessageBox.Show("Todos los datos se guardaron.", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Tool.MostrarError(ex);
            }
        }

        private void mnuSalir_Click(object? sender, EventArgs e)
        {
            VolverAlLogin = true;
            Close();
        }

        private void FrMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Desea guardar los cambios antes de salir?", "Salir",
                                             MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (r == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
            else if (r == DialogResult.Yes)
            {
                try
                {
                    Contexto.Instancia.GuardarTodo();
                }
                catch (Exception ex)
                {
                    Tool.MostrarError(ex);
                    e.Cancel = true;
                }
            }

            if (e.Cancel) VolverAlLogin = false;
        }
    }
}
