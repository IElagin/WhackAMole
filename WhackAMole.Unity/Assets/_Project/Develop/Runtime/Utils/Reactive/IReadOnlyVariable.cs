using System;

namespace _Project.Develop.Runtime.Utils.Reactive
{
    public interface IReadOnlyVariable<T>
    {
        public T Value { get; }

        // The first notification is synchronous, including when a screen is reopened.
        public IDisposable Subscribe(Action<T> observer);
    }
}
