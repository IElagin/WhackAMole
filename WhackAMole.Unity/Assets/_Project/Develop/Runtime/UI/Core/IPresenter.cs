using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Core
{
    public interface IPresenter : IDisposable
    {
        UniTask InitializeAndShowAsync(CancellationToken cancellationToken);
    }
}
