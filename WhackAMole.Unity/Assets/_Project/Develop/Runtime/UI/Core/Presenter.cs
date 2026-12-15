using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Core
{
    public abstract class Presenter : IPresenter
    {
        private readonly CancellationTokenSource _lifetime = new();
        private readonly List<Presenter> _children = new();
        private bool _started;
        private event Action<Presenter> Disposing;

        protected CancellationToken Lifetime => _lifetime.Token;
        protected bool IsDisposed { get; private set; }

        public async UniTask InitializeAndShowAsync(CancellationToken cancellationToken)
        {
            if (_started || IsDisposed)
                throw new InvalidOperationException("A presenter can only be opened once.");

            _started = true;
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(Lifetime, cancellationToken);

            try
            {
                linked.Token.ThrowIfCancellationRequested();
                await OnShowAsync(linked.Token);
                linked.Token.ThrowIfCancellationRequested();
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        protected abstract UniTask OnShowAsync(CancellationToken cancellationToken);
        protected abstract void OnDispose();

        protected void AttachChild(Presenter child)
        {
            if (child.IsDisposed)
                return;

            if (IsDisposed)
            {
                child.Dispose();
                return;
            }

            _children.Add(child);
            child.Disposing += DetachChild;
        }

        private void DetachChild(Presenter child)
        {
            child.Disposing -= DetachChild;
            _children.Remove(child);
        }

        public void Dispose()
        {
            if (IsDisposed)
                return;

            IsDisposed = true;
            Disposing?.Invoke(this);
            _lifetime.Cancel();

            foreach (Presenter child in _children.ToArray())
                child.Dispose();

            OnDispose();
            _lifetime.Dispose();
        }
    }
}
