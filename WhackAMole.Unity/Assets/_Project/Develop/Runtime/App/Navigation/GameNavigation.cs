using _Project.Develop.Runtime.Gameplay;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.App.Navigation
{
    public sealed class GameNavigation
    {
        private readonly GameTransitionService _transitionService;
        private readonly ConfigsProviderService _configsProviderService;
        private readonly ILoadingScreen _loadingScreen;

        private GameNavigationConfig _config;

        public GameNavigation(
            GameTransitionService transitionService,
            ConfigsProviderService configsProviderService,
            ILoadingScreen loadingScreen)
        {
            _transitionService = transitionService;
            _configsProviderService = configsProviderService;
            _loadingScreen = loadingScreen;
        }

        private GameNavigationConfig Config
        {
            get
            {
                if (_config == null)
                    _config = _configsProviderService.GetConfig<GameNavigationConfig>();

                return _config;
            }
        }

        public void OpenMainMenu() => OpenMainMenu(_loadingScreen);

        public void OpenMainMenu(IFlowProgress progress) =>
            SwitchTo(Config.MainMenuSceneKey, null, progress);

        public void OpenGameplay(int levelNumber) =>
            SwitchTo(Config.GameplaySceneKey, new GameplayArgs(levelNumber), _loadingScreen);

        private void SwitchTo(string sceneKey, IInputSceneArgs sceneArgs, IFlowProgress progress)
        {
            // The transition must survive unloading the scene that requested it.
            _transitionService
                .SwitchToAsync(sceneKey, sceneArgs, progress, Application.exitCancellationToken)
                .Forget();
        }
    }
}
