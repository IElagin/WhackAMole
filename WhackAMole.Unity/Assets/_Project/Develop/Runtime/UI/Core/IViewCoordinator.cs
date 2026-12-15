using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Core
{
    public interface IViewCoordinator
    {
        void OnActivated(CancellationToken scopeCancellation);
        UniTask BootstrapAsync(CancellationToken cancellationToken);
        void OnDeactivated();
    }
}
