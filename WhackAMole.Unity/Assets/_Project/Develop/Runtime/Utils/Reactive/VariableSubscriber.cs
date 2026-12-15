using System;

namespace _Project.Develop.Runtime.Utils.Reactive
{
    internal sealed class VariableSubscriber<T> : IDisposable
    {
        private Action<T> _observer;
        private Action<VariableSubscriber<T>> _remove;

        public VariableSubscriber(Action<T> observer, Action<VariableSubscriber<T>> remove)
        {
            _observer = observer;
            _remove = remove;
        }

        public void Invoke(T value) => _observer?.Invoke(value);

        public void Dispose()
        {
            _observer = null;
            _remove?.Invoke(this);
            _remove = null;
        }
    }
}
