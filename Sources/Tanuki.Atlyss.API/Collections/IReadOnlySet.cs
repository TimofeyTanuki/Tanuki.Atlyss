using System.Collections.Generic;

namespace Tanuki.Atlyss.API.Collections;

public interface IReadOnlySet<T> : IReadOnlyCollection<T>
{
    public bool Contains(T item);
    public bool IsProperSubsetOf(IEnumerable<T> other);
    public bool IsProperSupersetOf(IEnumerable<T> other);
    public bool IsSubsetOf(IEnumerable<T> other);
    public bool IsSupersetOf(IEnumerable<T> other);
    public bool Overlaps(IEnumerable<T> other);
    public bool SetEquals(IEnumerable<T> other);
}
