namespace EcoResiduos.Contracts
{
    public interface IEntity<TId>
    {
        TId Id { get; }
    }
}
