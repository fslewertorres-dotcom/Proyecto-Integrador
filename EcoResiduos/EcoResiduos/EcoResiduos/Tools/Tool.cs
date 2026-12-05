using EcoResiduos.Exceptions;

namespace EcoResiduos.Tools
{
    internal static class Tool
    {
        public static void openForm<TForm>(Form parent) where TForm : Form, new()
        {
            TForm? form = null;
            foreach (Form abierto in Application.OpenForms)
            {
                if (abierto is TForm)
                {
                    form = (TForm)abierto;
                    break;
                }
            }

            if (form == null || form.IsDisposed)
            {
                form = new TForm();
                form.MdiParent = parent;
                form.StartPosition = FormStartPosition.Manual;
                form.Location = PosicionCentrada(parent, form);
                form.Show();
            }
            else
            {
                form.WindowState = FormWindowState.Normal;
                form.BringToFront();
                form.Activate();
            }
        }

        private static Point PosicionCentrada(Form parent, Form hijo)
        {
            MdiClient? area = null;
            foreach (Control control in parent.Controls)
            {
                if (control is MdiClient)
                {
                    area = (MdiClient)control;
                    break;
                }
            }

            if (area == null) return new Point(10, 10);
            int x = Math.Max(0, (area.ClientSize.Width - hijo.Width) / 2);
            int y = Math.Max(0, (area.ClientSize.Height - hijo.Height) / 2);
            return new Point(x, y);
        }

        public static void MostrarError(Exception ex)
        {
            if (ex is ValidacionException || ex is AutenticacionException)
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (ex is EcoResiduosException)
                MessageBox.Show(ex.Message, "Error en los datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show($"Ocurrió un error inesperado:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirmar(string mensaje)
        {
            DialogResult respuesta = MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return respuesta == DialogResult.Yes;
        }

        public static void AsignarSeguro(NumericUpDown control, double valor)
        {
            decimal v = (decimal)valor;
            if (v < control.Minimum) v = control.Minimum;
            if (v > control.Maximum) v = control.Maximum;
            control.Value = v;
        }

        public static async Task MostrarProgresoAsync(StatusStrip strip, string mensaje, Func<Task> trabajo)
        {
            var label = new ToolStripStatusLabel(mensaje);
            var barra = new ToolStripProgressBar { Style = ProgressBarStyle.Marquee, MarqueeAnimationSpeed = 30 };
            strip.Items.Add(label);
            strip.Items.Add(barra);
            try
            {
                await trabajo();
            }
            finally
            {
                strip.Items.Remove(label);
                strip.Items.Remove(barra);
            }
        }
    }
}
