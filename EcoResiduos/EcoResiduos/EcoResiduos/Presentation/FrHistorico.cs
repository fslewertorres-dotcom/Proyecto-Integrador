using System.Diagnostics;
using EcoResiduos.Domain;
using EcoResiduos.DynamicStructure;
using EcoResiduos.Infraestructure;
using EcoResiduos.Tools;

namespace EcoResiduos.Presentation
{
    /// <summary>
    /// Histórico de recolecciones: ordenamiento con nuestro QuickSort y búsqueda binaria por fecha.
    /// Se trabaja sobre un ARREGLO (copia de la lista enlazada) porque QuickSort y la búsqueda binaria
    /// necesitan acceso por índice en O(1), que la lista enlazada no tiene.
    /// </summary>
    public partial class FrHistorico : Form
    {
        private readonly Contexto _ctx = Contexto.Instancia;
        private Recoleccion[] _datos = Array.Empty<Recoleccion>();

        public FrHistorico()
        {
            InitializeComponent();
            Tema.EstilizarTabla(dgvHistorico);
            cbCampo.Items.AddRange(new object[] { "Fecha", "Litros", "Contenedor" });
            cbSentido.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbCampo.SelectedIndex = 0;
            cbSentido.SelectedIndex = 0;
            Recargar();
        }

        private void Recargar()
        {
            _datos = _ctx.Recolecciones.GetAll().ToArray();
            Mostrar();
            if (_datos.Length > 0) dtpFecha.Value = _datos[_datos.Length - 1].Fecha.Date;
            lblInfo.Text = $"{_datos.Length} recolecciones en el histórico.";
        }

        private void Mostrar()
        {
            dgvHistorico.Rows.Clear();
            foreach (Recoleccion r in _datos)
            {
                dgvHistorico.Rows.Add(r.Id, r.Fecha.ToString("yyyy-MM-dd HH:mm"), Formato.Nombre(r.Fecha.DayOfWeek),
                                      r.ContenedorId, DescribirContenedor(r.ContenedorId), r.Litros,
                                      Math.Round(r.Kg, 1), r.OperarioId);
            }
        }

        private string DescribirContenedor(long id)
        {
            Contenedor? c = _ctx.Contenedores.GetById(id);
            return c == null ? "(eliminado)" : _ctx.Describir(c);
        }

        // ---- Comparadores para el QuickSort: negativo si a va antes, 0 si son iguales, positivo si a va después ----
        private static int CompararPorFecha(Recoleccion a, Recoleccion b)
        {
            return a.Fecha.CompareTo(b.Fecha);
        }

        private static int CompararPorFechaDesc(Recoleccion a, Recoleccion b)
        {
            return b.Fecha.CompareTo(a.Fecha);
        }

        private static int CompararPorLitros(Recoleccion a, Recoleccion b)
        {
            return a.Litros.CompareTo(b.Litros);
        }

        private static int CompararPorLitrosDesc(Recoleccion a, Recoleccion b)
        {
            return b.Litros.CompareTo(a.Litros);
        }

        private static int CompararPorContenedor(Recoleccion a, Recoleccion b)
        {
            return a.ContenedorId.CompareTo(b.ContenedorId);
        }

        private static int CompararPorContenedorDesc(Recoleccion a, Recoleccion b)
        {
            return b.ContenedorId.CompareTo(a.ContenedorId);
        }

        /// <summary>La búsqueda binaria busca por la fecha de cada recolección.</summary>
        private static DateTime ObtenerFecha(Recoleccion r)
        {
            return r.Fecha;
        }

        /// <summary>Elige el comparador según el campo y el sentido seleccionados.</summary>
        private Comparison<Recoleccion> Comparador()
        {
            bool descendente = cbSentido.SelectedIndex == 1;
            if (cbCampo.SelectedIndex == 1)
            {
                if (descendente) return CompararPorLitrosDesc;
                return CompararPorLitros;
            }
            if (cbCampo.SelectedIndex == 2)
            {
                if (descendente) return CompararPorContenedorDesc;
                return CompararPorContenedor;
            }
            if (descendente) return CompararPorFechaDesc;
            return CompararPorFecha;
        }

        private void btnOrdenar_Click(object? sender, EventArgs e)
        {
            try
            {
                var sw = Stopwatch.StartNew();
                long comparaciones = Ordenamiento.QuickSort(_datos, Comparador());
                sw.Stop();
                Mostrar();
                double nLogN = _datos.Length * Math.Log2(Math.Max(2, _datos.Length));
                lblInfo.Text = $"QuickSort ordenó {_datos.Length} registros por {cbCampo.Text.ToLower()} con " +
                               $"{comparaciones:N0} comparaciones en {sw.Elapsed.TotalMilliseconds:0.###} ms " +
                               $"(referencia n·log₂n ≈ {nLogN:N0}).";
            }
            catch (Exception ex)
            {
                Tool.MostrarError(ex);
            }
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            if (_datos.Length == 0) return;
            try
            {
                // La búsqueda binaria SOLO funciona si el arreglo está ordenado por la misma clave.
                Ordenamiento.QuickSort(_datos, CompararPorFecha);
                cbCampo.SelectedIndex = 0;
                cbSentido.SelectedIndex = 0;
                Mostrar();

                DateTime dia = dtpFecha.Value.Date;
                int pos = Ordenamiento.BusquedaBinaria(_datos, dia, ObtenerFecha, out int comparaciones);

                if (pos < _datos.Length && _datos[pos].Fecha.Date == dia)
                {
                    dgvHistorico.ClearSelection();
                    dgvHistorico.Rows[pos].Selected = true;
                    dgvHistorico.CurrentCell = dgvHistorico.Rows[pos].Cells[0];
                    lblInfo.Text = $"Primera recolección del {dia:dd/MM/yyyy}: fila {pos + 1}. " +
                                   $"Búsqueda binaria: {comparaciones} comparaciones " +
                                   $"(una búsqueda lineal habría usado {pos + 1}).";
                }
                else
                {
                    lblInfo.Text = $"No hay recolecciones el {dia:dd/MM/yyyy} ({comparaciones} comparaciones).";
                }
            }
            catch (Exception ex)
            {
                Tool.MostrarError(ex);
            }
        }

        private void btnRecargar_Click(object? sender, EventArgs e)
        {
            Recargar();
        }
    }
}
