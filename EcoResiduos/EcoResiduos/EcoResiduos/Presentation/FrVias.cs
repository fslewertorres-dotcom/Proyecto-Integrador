using EcoResiduos.Domain;
using EcoResiduos.Exceptions;
using EcoResiduos.Infraestructure;
using EcoResiduos.Services;
using EcoResiduos.Tools;

namespace EcoResiduos.Presentation
{
    /// <summary>Edición de las vías del conjunto (aristas del grafo).</summary>
    public partial class FrVias : Form
    {
        private readonly Contexto _ctx = Contexto.Instancia;
        private readonly ServicioVias _servicio;
        private bool _cargando;

        public FrVias()
        {
            InitializeComponent();
            Tema.EstilizarTabla(dgvVias);
            _servicio = new ServicioVias(_ctx);
            ConfigurarCombo(cbOrigen);
            ConfigurarCombo(cbDestino);
            CargarTabla();
            Limpiar();
        }

        private void ConfigurarCombo(ComboBox combo)
        {
            combo.DisplayMember = nameof(PuntoRecoleccion.Nombre);
            combo.ValueMember = nameof(PuntoRecoleccion.Id);
            // Cada combo necesita su propia lista; si comparten la misma, al cambiar uno cambia el otro.
            List<PuntoRecoleccion> puntos = new List<PuntoRecoleccion>();
            foreach (PuntoRecoleccion p in _ctx.Puntos.GetAll())
            {
                puntos.Add(p);
            }
            combo.DataSource = puntos;
        }

        // La distancia se calcula sola cada vez que cambia el origen o el destino.
        private void cbOrigen_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarDistancia();
        }

        private void cbDestino_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarDistancia();
        }

        private string NombrePunto(long id)
        {
            PuntoRecoleccion? p = _ctx.Puntos.GetById(id);
            if (p == null) return $"¿{id}?";
            return p.Nombre;
        }

        private void CargarTabla()
        {
            _cargando = true;
            dgvVias.Rows.Clear();
            foreach (Via v in _ctx.Vias.GetAll())
            {
                dgvVias.Rows.Add(v.Id, NombrePunto(v.OrigenId), NombrePunto(v.DestinoId), v.DistanciaMetros);
            }
            _cargando = false;
        }

        private void dgvVias_SelectionChanged(object? sender, EventArgs e)
        {
            if (_cargando || dgvVias.CurrentRow == null) return;
            long id = Convert.ToInt64(dgvVias.CurrentRow.Cells[0].Value);
            Via? v = _ctx.Vias.GetById(id);
            if (v == null) return;

            Tool.AsignarSeguro(numId, v.Id);
            cbOrigen.SelectedValue = v.OrigenId;
            cbDestino.SelectedValue = v.DestinoId;
            ActualizarDistancia();
        }

        /// <summary>Muestra la distancia entre el origen y el destino elegidos (solo lectura).</summary>
        private void ActualizarDistancia()
        {
            txtDistancia.Text = "—";
            if (cbOrigen.SelectedValue is long && cbDestino.SelectedValue is long)
            {
                long o = (long)cbOrigen.SelectedValue;
                long d = (long)cbDestino.SelectedValue;
                if (o != d && _ctx.Puntos.Exist(o) && _ctx.Puntos.Exist(d))
                    txtDistancia.Text = _servicio.DistanciaEuclidiana(o, d).ToString("0.00") + " m";
            }
        }

        // La distancia se pasa en 0 para que el servicio la calcule siempre con las coordenadas.
        private Via LeerFormulario()
        {
            long origen = 0;
            long destino = 0;
            if (cbOrigen.SelectedValue is long) origen = (long)cbOrigen.SelectedValue;
            if (cbDestino.SelectedValue is long) destino = (long)cbDestino.SelectedValue;
            return _servicio.Preparar((long)numId.Value, origen, destino, 0);
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                _ctx.Vias.Add(LeerFormulario());
                CargarTabla();
                Limpiar();
            }
            catch (EcoResiduosException ex)
            {
                Tool.MostrarError(ex);
            }
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            try
            {
                _ctx.Vias.Update(LeerFormulario());
                CargarTabla();
            }
            catch (EcoResiduosException ex)
            {
                Tool.MostrarError(ex);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            long id = (long)numId.Value;
            if (!_ctx.Vias.Exist(id))
            {
                Tool.MostrarError(new ValidacionException($"No existe una vía con el Id {id}."));
                return;
            }
            if (!Tool.Confirmar($"¿Eliminar la vía {id}?")) return;
            try
            {
                _ctx.Vias.Delete(id);
                CargarTabla();
                Limpiar();
                AdvertirSiHayAislados();
            }
            catch (EcoResiduosException ex)
            {
                Tool.MostrarError(ex);
            }
        }

        private void AdvertirSiHayAislados()
        {
            List<string> aislados = _servicio.PuntosInalcanzables();
            if (aislados.Count > 0)
                MessageBox.Show("Atención: ya no hay camino desde el acopio hasta:\n• " + string.Join("\n• ", aislados) +
                                "\n\nLa ruta del día fallará hasta que se conecten otra vez.",
                                "Vías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            Tool.AsignarSeguro(numId, Contexto.SiguienteId(_ctx.Vias.GetAll()));
            if (cbOrigen.Items.Count > 0) cbOrigen.SelectedIndex = 0;
            if (cbDestino.Items.Count > 1) cbDestino.SelectedIndex = 1;
            ActualizarDistancia();
        }

        private async void btnGuardar_Click(object? sender, EventArgs e)
        {
            btnGuardar.Enabled = false;
            try
            {
                int corregidas = _servicio.RecalcularDistancias();
                if (corregidas > 0) CargarTabla();
                await _ctx.Vias.CommitAsync();
                string detalle = corregidas > 0 ? $"\nSe corrigió la distancia de {corregidas} vía(s) según las coordenadas." : "";
                MessageBox.Show("Vías guardadas en vias.txt." + detalle,
                                "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Tool.MostrarError(ex);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }
    }
}
