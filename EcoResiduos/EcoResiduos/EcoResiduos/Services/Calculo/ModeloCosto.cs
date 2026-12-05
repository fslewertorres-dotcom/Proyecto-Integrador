using EcoResiduos.Domain;

namespace EcoResiduos.Services.Calculo
{
    public static class ModeloCosto
    {
        public static double TiempoMinutos(double distanciaMetros, int contenedores)
        {
            return distanciaMetros / ConstantesModelo.VelocidadMetrosPorMinuto
                 + contenedores * ConstantesModelo.MinutosPorContenedor;
        }

        public static double Costo(double distanciaMetros, int contenedores)
        {
            return TiempoMinutos(distanciaMetros, contenedores) / 60 * ConstantesModelo.CostoHoraOperario;
        }
    }
}
