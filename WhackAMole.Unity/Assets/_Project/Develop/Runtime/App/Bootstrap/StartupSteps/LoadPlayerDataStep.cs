using System.Threading;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Meta.SaveData;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Bootstrap.StartupSteps
{
    public sealed class LoadPlayerDataStep : IFlowStep
    {
        private readonly DataProvider<PlayerData> _provider;

        public LoadPlayerDataStep(DataProvider<PlayerData> provider) => _provider = provider;

        public string Name => "Load player data";

        public async UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage("Загрузка прогресса");
            // Render the stage before synchronous local file I/O.
            await UniTask.NextFrame(cancellationToken: cancellationToken);
            await _provider.LoadAsync(cancellationToken);
        }
    }
}
