namespace EcoResiduos.Exceptions
{
    public class EcoResiduosException : Exception
    {
        public EcoResiduosException(string mensaje) : base(mensaje) { }
        public EcoResiduosException(string mensaje, Exception interna) : base(mensaje, interna) { }
    }

    public class DatosInvalidosException : EcoResiduosException
    {
        public DatosInvalidosException(string mensaje) : base(mensaje) { }
        public DatosInvalidosException(string mensaje, Exception interna) : base(mensaje, interna) { }
    }

    public class AutenticacionException : EcoResiduosException
    {
        public AutenticacionException(string mensaje) : base(mensaje) { }
    }

    public class ValidacionException : EcoResiduosException
    {
        public ValidacionException(string mensaje) : base(mensaje) { }
    }
}
