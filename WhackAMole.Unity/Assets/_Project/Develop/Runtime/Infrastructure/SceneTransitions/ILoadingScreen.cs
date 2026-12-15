using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public interface ILoadingScreen
    {
        bool BlocksInput { get; }

        // Every call takes a hold synchronously, including a cancelled wait.
        UniTask ShowAsync(CancellationToken token);
        UniTask HideAsync();
    }
}
