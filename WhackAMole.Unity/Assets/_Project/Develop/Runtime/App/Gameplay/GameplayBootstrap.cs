using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.UI.Gameplay;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public sealed class GameplayBootstrap : ISceneBootstrap
    {
        private const string FLOW_NAME = "Gameplay startup";

        private readonly FlowRunner _runner;
        private readonly GameplayStartupSteps _startupSteps;
        private readonly GameplayRunLoop _runLoop;
        private readonly GameplayPresenter _presenter;

        public GameplayBootstrap(FlowRunner runner, GameplayStartupSteps startupSteps,
            GameplayRunLoop runLoop, GameplayPresenter presenter)
        {
            _runner = runner;
            _startupSteps = startupSteps;
            _runLoop = runLoop;
            _presenter = presenter;
        }

        public UniTask InitializeAsync(IFlowProgress progress, CancellationToken cancellationToken) =>
            _runner.RunAsync(FLOW_NAME, _startupSteps.Build(), progress, cancellationToken);

        public void Run()
        {
            _runLoop.Run();
            _presenter.Run();
        }
    }
}
