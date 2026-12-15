using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public sealed class GameTransitionService
    {
        private const float SCENE_LOAD_SHARE = 0.3f;

        private readonly ScenesService _scenesService;
        private readonly ILoadingScreen _loadingScreen;
        private bool _isRunning;

        public GameTransitionService(ScenesService scenesService, ILoadingScreen loadingScreen)
        {
            _scenesService = scenesService;
            _loadingScreen = loadingScreen;
        }

        public async UniTask SwitchToAsync(
            string sceneKey,
            IInputSceneArgs sceneArgs,
            IFlowProgress progress,
            CancellationToken cancellationToken)
        {
            if (_isRunning)
                return;

            _isRunning = true;
            ISceneBootstrap bootstrap;

            try
            {
                await _loadingScreen.ShowAsync(cancellationToken);
                progress.SetStage("Загрузка сцены");
                progress.Report(0f);

                Scene scene = await _scenesService.SwitchToAsync(
                    sceneKey, cancellationToken, sceneArgs, new RangeProgress(progress, 0f, SCENE_LOAD_SHARE));

                cancellationToken.ThrowIfCancellationRequested();
                LifetimeScope scope = ResolveScope(scene, sceneKey);
                bootstrap = scope.Container.Resolve<ISceneBootstrap>();

                using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken, scope.destroyCancellationToken);
                await bootstrap.InitializeAsync(new RangeProgress(progress, SCENE_LOAD_SHARE, 1f), lifetime.Token);
                lifetime.Token.ThrowIfCancellationRequested();
            }
            finally
            {
                try
                {
                    await _loadingScreen.HideAsync();
                }
                finally
                {
                    _isRunning = false;
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            bootstrap.Run();
        }

        private static LifetimeScope ResolveScope(Scene scene, string sceneKey)
        {
            LifetimeScope scope = LifetimeScope.Find<LifetimeScope>(scene);

            if (scope == null || scope.Container == null)
                throw new InvalidOperationException($"Scene '{sceneKey}' has no built LifetimeScope.");

            return scope;
        }
    }
}
