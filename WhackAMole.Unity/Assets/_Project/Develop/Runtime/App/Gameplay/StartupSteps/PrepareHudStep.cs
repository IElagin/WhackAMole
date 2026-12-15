using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.UI.Gameplay;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Gameplay.StartupSteps
{
    public sealed class PrepareHudStep : IFlowStep
    {
        private readonly GameplayPresenter _presenter;

        public PrepareHudStep(GameplayPresenter presenter) => _presenter = presenter;

        public string Name => "Prepare HUD";

        public async UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage("Подготовка интерфейса");
            await _presenter.PrepareAsync(cancellationToken);
            progress.Report(1f);
        }
    }
}
