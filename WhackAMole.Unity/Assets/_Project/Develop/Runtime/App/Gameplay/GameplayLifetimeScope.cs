using _Project.Develop.Runtime.App.Gameplay.StartupSteps;
using _Project.Develop.Runtime.Gameplay;
using _Project.Develop.Runtime.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.Moles;
using _Project.Develop.Runtime.Gameplay.Run;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Gameplay;
using _Project.Develop.Runtime.UI.Popups;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayLifetimeScope : LifetimeScope
    {
        [SerializeField] private HoleGrid _holeGrid;

        protected override void Configure(IContainerBuilder builder)
        {
            InstallStartupSteps(builder);

            builder.RegisterComponent(_holeGrid);
            builder.InstallViewCore("Gameplay");
            builder.Register<PopupService>(Lifetime.Scoped).AsSelf().As<IPopupService>();
            builder.Register<PopupPresenter>(Lifetime.Transient);
            builder.Register<GameplayScreenPresenter>(Lifetime.Transient);
            builder.Register<ScreenCoordinator<GameplayScreenPresenter>>(Lifetime.Scoped)
                .WithParameter(new ScreenSource("UI/Gameplay"));
            builder.Register<SceneUIScope<GameplayScreenPresenter>>(Lifetime.Scoped);
            builder.Register<HudPresenter>(Lifetime.Transient);
            builder.Register<ResultPresenter>(Lifetime.Transient);

            builder.Register<CurrentLevel>(Lifetime.Singleton);
            builder.Register<GameplayConsole>(Lifetime.Singleton);
            builder.Register<MoleFactory>(Lifetime.Singleton);
            builder.Register<MoleField>(Lifetime.Singleton);
            builder.Register<RunSession>(Lifetime.Singleton);
            builder.Register<RunFinisher>(Lifetime.Singleton);

            builder.Register<MoleSpawner>(Lifetime.Singleton);
            builder.Register<WhackService>(Lifetime.Singleton);
            builder.Register<WhackInput>(Lifetime.Singleton);
            builder.Register<RunEndInput>(Lifetime.Singleton).AsSelf().As<IRunEndControls>();
            builder.Register<RunStatesFactory>(Lifetime.Singleton);
            builder.RegisterEntryPoint<GameplayRunLoop>().AsSelf();
        }

        private static void InstallStartupSteps(IContainerBuilder builder)
        {
            builder.Register<ISceneBootstrap, GameplayBootstrap>(Lifetime.Singleton);
            builder.Register<GameplayStartupSteps>(Lifetime.Singleton);
            builder.Register<FlowStepsFactory>(Lifetime.Singleton);

            builder.Register<LoadMolePrefabStep>(Lifetime.Transient);
            builder.Register<BuildMoleFieldStep>(Lifetime.Transient);
        }
    }
}
