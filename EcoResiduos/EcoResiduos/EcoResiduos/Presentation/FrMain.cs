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

        /// <summary>
        /// true cuando el usuario eligió Archivo → Salir: se cierra la sesión y Program vuelve a mostrar el login.
        /// Si cierra la ventana con la X, queda en false y el programa termina.
        /// </summary>
        public bool VolverAlLogin { get; private set; }

        // ========================= FONDO DE LA VENTANA =========================
        // El área donde se abren los formularios hijos es blanca y en el centro
        // se dibuja el símbolo de reciclaje con el nombre del programa debajo.

        /// <summary>Busca el área de los formularios hijos (MdiClient) y le pone el fondo blanco.</summary>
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

        /// <summary>Al cambiar el tamaño se vuelve a pintar, para que el logo quede centrado.</summary>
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
                // Alto de las dos líneas juntas, para centrarlas en la ventana
                float altoBloque = g.MeasureString("♻", icono).Height + g.MeasureString("EcoResiduos", titulo).Height;
                float y = (todo.Height - altoBloque) / 2;

                y = DibujarCentrado(g, "♻", icono, Tema.Verde, todo.Width, y);
                DibujarCentrado(g, "EcoResiduos", titulo, Tema.VerdeOscuro, todo.Width, y);
            }
        }

        /// <summary>Escribe una línea centrada a lo ancho y devuelve dónde empieza la siguiente.</summary>
        private static float DibujarCentrado(Graphics g, string texto, Font fuente, Color color, int anchoArea, float y)
        {
            SizeF tamano = g.MeasureString(texto, fuente);
            using (SolidBrush pincel = new SolidBrush(color))
            {
                g.DrawString(texto, fuente, pincel, (anchoArea - tamano.Width) / 2, y);
            }
            return y + tamano.Height;
        }

        /// <summary>Polimorfismo: cada tipo de usuario dice qué puede hacer, y el menú se arma con eso.</summary>
        private void AplicarPermisos()
        {
            Usuario? usuario = Sesion.UsuarioActual;
            if (usuario == null) throw new InvalidOperationException("No hay una sesión iniciada.");
            mnuConfiguracion.Visible = usuario.PuedeConfigurar;
            mnuAnalisis.Visible = usuario.PuedeVerAnalisis;
            Text = $"EcoResiduos — {usuario}";
        }

        /// <summary>Los formularios hijos la llaman cuando cambia el reloj de simulación.</summary>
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

        /// <summary>Archivo → Salir: cierra la sesión y vuelve al formulario de inicio de sesión.</summary>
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

            // Si al final no se cerró, el usuario sigue en la sesión: no hay que volver al login.
            if (e.Cancel) VolverAlLogin = false;
        }
    }
}
