namespace EcoResiduos.Contracts
{
    public interface IFactory<T>
    {
        static abstract T Create(string textCsv);
    }
}
