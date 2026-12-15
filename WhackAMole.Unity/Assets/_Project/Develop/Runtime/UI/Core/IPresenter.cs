using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Core
{
    public interface IPresenter : IDisposable
    {
        PresenterState State { get; }
        UniTask InitializeAsync(CancellationToken cancellationToken);
        UniTask ShowAsync(CancellationToken cancellationToken);
        UniTask HideAsync(CancellationToken cancellationToken);
        UniTask HideAndDisposeAsync(CancellationToken cancellationToken);
        UniTask InitializeAndShowAsync(CancellationToken cancellationToken);
    }
}
