namespace Streamer.Domain.Core
{
    public abstract record class Entity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
    }
}
