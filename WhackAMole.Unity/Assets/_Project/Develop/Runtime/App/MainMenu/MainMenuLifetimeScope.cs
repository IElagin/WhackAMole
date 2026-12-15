using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.MainMenu;
using _Project.Develop.Runtime.UI.Popups;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<LevelSelector>(Lifetime.Singleton);
            builder.Register<PopupService>(Lifetime.Scoped);
            builder.Register<MainMenuScreenPresenter>(Lifetime.Transient);
            builder.Register<ScreenCoordinator<MainMenuScreenPresenter>>(Lifetime.Scoped);

            builder.Register<ISceneBootstrap, MainMenuBootstrap>(Lifetime.Singleton);
            builder.Register<MainMenuStartupSteps>(Lifetime.Singleton);
            builder.Register<FlowStepsFactory>(Lifetime.Singleton);

            builder.RegisterEntryPoint<MainMenuInput>().AsSelf();
        }
    }
}
