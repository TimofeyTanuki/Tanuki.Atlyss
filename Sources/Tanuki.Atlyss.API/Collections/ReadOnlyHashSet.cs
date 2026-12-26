using System;
using System.Collections;
using System.Collections.Generic;

namespace Tanuki.Atlyss.API.Collections;

public sealed class ReadOnlyHashSet<T>(HashSet<T> hashSet) : IReadOnlySet<T>
{
    private readonly HashSet<T> hashSet = hashSet ?? throw new ArgumentNullException(nameof(hashSet));

    public IEqualityComparer<T> Comparer => hashSet.Comparer;

    public int Count => hashSet.Count;
    public bool Contains(T item) => hashSet.Contains(item);

    public HashSet<T>.Enumerator GetEnumerator() => hashSet.GetEnumerator();
    IEnumerator<T> IEnumerable<T>.GetEnumerator() => hashSet.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => hashSet.GetEnumerator();

    public bool IsProperSubsetOf(IEnumerable<T> other) => hashSet.IsProperSubsetOf(other);
    public bool IsProperSupersetOf(IEnumerable<T> other) => hashSet.IsProperSupersetOf(other);
    public bool IsSubsetOf(IEnumerable<T> other) => hashSet.IsSubsetOf(other);
    public bool IsSupersetOf(IEnumerable<T> other) => hashSet.IsSupersetOf(other);
    public bool Overlaps(IEnumerable<T> other) => hashSet.Overlaps(other);
    public bool SetEquals(IEnumerable<T> other) => hashSet.SetEquals(other);
}
