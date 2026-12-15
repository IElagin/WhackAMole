using System;
using System.Threading;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.UI.Loading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer.Unity;
using _Project.Develop.Runtime.UI.Core;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IAsyncStartable
    {
        private const string FLOW_NAME = "App startup";
        private const float STARTUP_SHARE = 0.5f;
        private const int TARGET_FRAME_RATE = 60;

        private readonly GlobalUIScope _globalUI;
        private readonly FlowRunner _runner;
        private readonly AppStartupSteps _startupSteps;
        private readonly GameNavigation _gameNavigation;
        private readonly ILoadingScreen _loadingScreen;
        private readonly LoadingScreenModel _loadingModel;

        public AppBootstrap(
            GlobalUIScope globalUI,
            FlowRunner runner,
            AppStartupSteps startupSteps,
            GameNavigation gameNavigation,
            ILoadingScreen loadingScreen,
            LoadingScreenModel loadingModel)
        {
            _globalUI = globalUI;
            _runner = runner;
            _startupSteps = startupSteps;
            _gameNavigation = gameNavigation;
            _loadingScreen = loadingScreen;
            _loadingModel = loadingModel;
        }

        public async UniTask StartAsync(CancellationToken cancellationToken)
        {
            SetupApp();
            await _globalUI.ActivateAsync(cancellationToken);

            try
            {
                await _loadingScreen.ShowAsync(cancellationToken);
                var startup = new RangeProgress(_loadingModel, 0f, STARTUP_SHARE);
                await _runner.RunAsync(FLOW_NAME, _startupSteps.Build(), startup, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                // The transition acquires its own hold before Bootstrap can be unloaded.
                _gameNavigation.OpenMainMenu(new RangeProgress(_loadingModel, STARTUP_SHARE, 1f));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Stopping Play during startup is expected.
            }
            finally
            {
                await _loadingScreen.HideAsync();
            }
        }

        private static void SetupApp()
        {
            Application.targetFrameRate = TARGET_FRAME_RATE;
            QualitySettings.vSyncCount = 0;
        }

    }
}
