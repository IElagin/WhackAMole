using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Utils.Reactive
{
    public sealed class ReactiveVariable<T> : IReadOnlyVariable<T>
    {
        private readonly IEqualityComparer<T> _comparer;
        private T _value;
        private event Action<T> Changed;

        public ReactiveVariable(T value = default, IEqualityComparer<T> comparer = null)
        {
            _value = value;
            _comparer = comparer ?? EqualityComparer<T>.Default;
        }

        public T Value
        {
            get => _value;
            set
            {
                if (_comparer.Equals(_value, value))
                    return;

                _value = value;
                Changed?.Invoke(value);
            }
        }

        public IDisposable Subscribe(Action<T> observer)
        {
            var subscription = new VariableSubscriber<T>(observer, Unsubscribe);
            Changed += subscription.Invoke;

            try
            {
                subscription.Invoke(_value);
                return subscription;
            }
            catch
            {
                subscription.Dispose();
                throw;
            }
        }

        private void Unsubscribe(VariableSubscriber<T> subscriber) => Changed -= subscriber.Invoke;
    }
}
