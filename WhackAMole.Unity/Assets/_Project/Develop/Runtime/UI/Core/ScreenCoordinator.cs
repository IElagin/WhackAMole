using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Core
{
    // One coordinator per scene. Keep the screen owned even during its first await.
    public sealed class ScreenCoordinator<T> : IFlowStep, IDisposable where T : Presenter
    {
        private readonly T _screen;

        public ScreenCoordinator(T screen)
        {
            _screen = screen;
        }

        public string Name => "Activate scene UI";

        public async UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage("Подготовка интерфейса");
            await _screen.InitializeAndShowAsync(cancellationToken);
            progress.Report(1f);
        }

        public void Dispose() => _screen.Dispose();
    }
}
