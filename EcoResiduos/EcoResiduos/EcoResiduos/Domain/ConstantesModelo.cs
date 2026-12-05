namespace EcoResiduos.Domain
{
    /// <summary>
    /// Supuestos del modelo con su fuente. Si cambian un valor, cambia todo el sistema.
    /// </summary>
    public static class ConstantesModelo
    {
        // --- Supuestos del equipo ---
        /// <summary>Densidad de residuo doméstico suelto (valor típico 0,15–0,30 kg/L).</summary>
        public const double DensidadKgPorLitro = 0.2;
        /// <summary>Por encima de este porcentaje el contenedor entra a la ruta sí o sí.</summary>
        public const double UmbralObligatorio = 0.80;
        /// <summary>Entra a la ruta todo contenedor que se llene en menos de estas horas.</summary>
        public const double HorizonteRutaHoras = 24;
        /// <summary>Las zonas sociales (piscina, gimnasio, asados, parque) entran a la ruta desde este porcentaje.</summary>
        public const double UmbralZonaSocial = 0.30;
        /// <summary>"Aprovechar el viaje": si el operario ya pasa por el punto, vacía los que estén desde este porcentaje.</summary>
        public const double UmbralAprovecharViaje = 0.40;
        /// <summary>Velocidad del operario empujando el carro (≈ 0,8 m/s).</summary>
        public const double VelocidadMetrosPorMinuto = 48;
        /// <summary>Tiempo para vaciar un contenedor en el carro.</summary>
        public const double MinutosPorContenedor = 2;
        /// <summary>Costo por hora del operario (supuesto, COP).</summary>
        public const double CostoHoraOperario = 9000;
    }
}
