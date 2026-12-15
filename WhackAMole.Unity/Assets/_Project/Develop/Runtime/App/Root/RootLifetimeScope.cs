using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.App.Configs;
using _Project.Develop.Runtime.App.Input;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Gameplay.Levels;
using _Project.Develop.Runtime.Infrastructure.ApplicationStatus;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.ConfigsService.ConfigLoader;
using _Project.Develop.Runtime.Infrastructure.DataManagement;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Keys;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Repository;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Serializer;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Serializer.Migrations;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using _Project.Develop.Runtime.Meta.SaveData;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Loading;
using _Project.Develop.Runtime.UI.Assets;
using _Project.Develop.Runtime.UI.Wallet;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Root
{
    public class RootLifetimeScope : LifetimeScope
    {
        private const string BUFFER_SCENE_KEY = "Empty";

        protected override void Configure(IContainerBuilder builder)
        {
            InstallSceneLoading(builder);
            InstallFlow(builder);
            InstallUI(builder);
            InstallNavigation(builder);
            InstallConfigs(builder);
            InstallMeta(builder);
            InstallSaves(builder);
            InstallInput(builder);
            InstallApplicationStatus(builder);
        }

        private void InstallSceneLoading(IContainerBuilder builder)
        {
            builder.Register<ISceneLoader, BuiltInSceneLoader>(Lifetime.Singleton);
            builder.Register<ScenesService>(Lifetime.Singleton).WithParameter("bufferSceneKey", BUFFER_SCENE_KEY);
        }

        private void InstallFlow(IContainerBuilder builder)
        {
            builder.Register<FlowRunner>(Lifetime.Singleton);
            builder.Register<FlowProgressLog>(Lifetime.Singleton);
        }

        private void InstallUI(IContainerBuilder builder)
        {
            var root = UnityEngine.Resources.Load<UIRoot>("UI/UIRoot");
            builder.RegisterComponentInNewPrefab(root, Lifetime.Singleton).DontDestroyOnLoad();
            builder.Register<LoadingScreenModel>(Lifetime.Singleton);
            builder.Register<LoadingScreenCoordinator>(Lifetime.Singleton).AsSelf().As<ILoadingScreen>();
            builder.Register<IAssetsLoader, ResourcesAssetsLoader>(Lifetime.Singleton);
            builder.InstallViewCore("Global");
            builder.Register<LoadingScreenPresenter>(Lifetime.Transient);
            builder.Register<GlobalUIScope>(Lifetime.Singleton);
        }

        private void InstallNavigation(IContainerBuilder builder)
        {
            builder.Register<GameTransitionService>(Lifetime.Singleton);
            builder.Register<GameNavigation>(Lifetime.Singleton);
        }

        private void InstallApplicationStatus(IContainerBuilder builder)
        {
            builder.RegisterComponentOnNewGameObject<ApplicationLifecycleNotifier>(Lifetime.Singleton)
                .DontDestroyOnLoad()
                .As<IApplicationLifecycleNotifier>();

            builder.RegisterEntryPoint<ApplicationLifecycleLog>();
        }

        private void InstallMeta(IContainerBuilder builder)
        {
            builder.Register<WalletService>(Lifetime.Singleton).AsSelf().As<IDataHandler<PlayerData>>();
            builder.Register<PlayerProgressService>(Lifetime.Singleton).AsSelf().As<IDataHandler<PlayerData>>();
        }

        private void InstallSaves(IContainerBuilder builder)
        {
            builder.Register<ISaveKeyProvider, SaveKeyProvider>(Lifetime.Singleton)
                .WithParameter<IReadOnlyDictionary<Type, string>>(new Dictionary<Type, string>
                {
                    [typeof(PlayerData)] = "WhackAMolePlayer",
                });

            builder.Register<IDataRepository, LocalDataRepository>(Lifetime.Singleton);
            builder.Register<ISaveMigration, PlayerDataV1ToV2>(Lifetime.Singleton);
            builder.Register<ISaveMigrator, SaveMigrator>(Lifetime.Singleton);
            builder.Register<ISaveSerializer, JsonSaveSerializer>(Lifetime.Singleton);
            builder.Register<SaveLoadService>(Lifetime.Singleton);
            builder.RegisterFactory<PlayerData>(resolver => () => PlayerData.CreateNew(
                resolver.Resolve<ConfigsProviderService>().GetConfig<GameConfig>().StartingGold), Lifetime.Singleton);
            builder.Register<DataProvider<PlayerData>>(Lifetime.Singleton).AsSelf().As<IDataProvider>();
            builder.RegisterEntryPoint<SaveAllDataOnAppLifecycle>();
        }

        private void InstallInput(IContainerBuilder builder)
        {
            builder.Register<KeyboardInput>(Lifetime.Singleton);
        }

        private void InstallConfigs(IContainerBuilder builder)
        {
            builder.Register<ConfigsProviderService>(Lifetime.Singleton);

            builder.Register<IConfigLoader, ResourcesConfigLoader>(Lifetime.Singleton)
                .WithParameter<IReadOnlyDictionary<Type, string>>(new Dictionary<Type, string>
                {
                    [typeof(CurrencyPresentationCatalog)] = "Configs/CurrencyPresentationCatalog",
                    [typeof(GameNavigationConfig)] = "Configs/GameNavigationConfig",
                    [typeof(GameConfig)] = "Configs/GameConfig",
                    [typeof(LevelsConfig)] = "Configs/LevelsConfig",
                });
        }
    }
}
