using EcoResiduos.Domain;
using EcoResiduos.Infraestructure;
using EcoResiduos.Services.Calculo;
using EcoResiduos.Tools;

namespace EcoResiduos.Presentation
{
    /// <summary>
    /// Predicción de llenado (integral): cuándo se va a llenar el contenedor elegido.
    /// Muestra solo el resultado y una explicación corta; el desarrollo matemático está en Documentos.
    /// </summary>
    public partial class FrPrediccion : Form
    {
        private readonly Contexto _ctx = Contexto.Instancia;

        // Contenedores en el mismo orden en que aparecen en la lista desplegable.
        private readonly Contenedor[] _contenedores;

        public FrPrediccion()
        {
            InitializeComponent();

            _contenedores = _ctx.Contenedores.GetAll().ToArray();
            foreach (Contenedor c in _contenedores)
            {
                cbContenedor.Items.Add(c.Id + " · " + _ctx.Describir(c));
            }
            if (cbContenedor.Items.Count > 0) cbContenedor.SelectedIndex = 0;
        }

        private void btnPredecir_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cbContenedor.SelectedIndex < 0) return;
                Contenedor c = _contenedores[cbContenedor.SelectedIndex];
                PuntoRecoleccion? p = _ctx.Puntos.GetById(c.PuntoId);
                if (p == null) return;

                DateTime ahora = _ctx.Reloj;
                double horas = Prediccion.HorasParaLlenarse(c, p.Tipo, ahora);

                // Resultado principal
                if (double.IsInfinity(horas))
                {
                    lblResultadoValor.Text = "Más de 1 semana";
                    lblResultadoFecha.Text = "No necesita recolección pronto.";
                }
                else
                {
                    DateTime cuando = ahora.AddHours(horas);
                    lblResultadoValor.Text = horas.ToString("0.0") + " horas";
                    lblResultadoFecha.Text = "El " + Formato.Nombre(cuando.DayOfWeek).ToLower() + " " + cuando.ToString("dd/MM") +
                                             " a las " + cuando.ToString("HH:mm");
                }

                double horasConstante = Prediccion.HorasConTasaConstante(c);
                if (double.IsInfinity(horasConstante))
                    lblComparacion.Text = "";
                else
                    lblComparacion.Text = "Si la basura cayera siempre al mismo ritmo serían " + horasConstante.ToString("0.0") + " horas.";

                // Nivel actual
                double porcentaje = c.Porcentaje;
                pnlNivelRelleno.Width = (int)(pnlNivelBarra.Width * Math.Min(100, porcentaje) / 100);
                pnlNivelRelleno.BackColor = ColorSegunNivel(porcentaje);
                lblNivelTexto.Text = c.NivelLitros.ToString("0") + " de " + c.CapacidadLitros.ToString("0") +
                                     " litros (" + porcentaje.ToString("0") + " %)";

                // Gráfico: nivel cada 3 horas
                double[] valores = new double[9];
                string[] etiquetas = new string[9];
                for (int i = 0; i <= 8; i++)
                {
                    int h = i * 3;
                    double nivel = Prediccion.NivelFuturo(c, p.Tipo, ahora, h);
                    valores[i] = nivel / c.CapacidadLitros * 100;
                    etiquetas[i] = ahora.AddHours(h).ToString("HH:mm");
                }
                graficoNivel.Titulo = "Nivel proyectado: " + _ctx.Describir(c);
                graficoNivel.MostrarDatos(valores, etiquetas);
            }
            catch (Exception ex)
            {
                Tool.MostrarError(ex);
            }
        }

        private static Color ColorSegunNivel(double porcentaje)
        {
            if (porcentaje >= 80) return Tema.Rojo;
            if (porcentaje >= 50) return Tema.Amarillo;
            return Tema.Verde;
        }
    }
}
