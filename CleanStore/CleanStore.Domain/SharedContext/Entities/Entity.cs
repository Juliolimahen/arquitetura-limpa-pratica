namespace  CleanStore.Domain.SharedContext.Entities;

public abstract class Entity(Guid id) : IEquatable<Guid>, IEquatable<Entity>
{
    public bool Equals(Guid other)
    {
        throw new NotImplementedException();
    }

    public bool Equals(Entity? other)
    {
        throw new NotImplementedException();
    }
}