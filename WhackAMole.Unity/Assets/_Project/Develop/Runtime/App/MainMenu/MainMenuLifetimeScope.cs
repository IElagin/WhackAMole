using _Project.Develop.Runtime.UI.Wallet;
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
            builder.InstallViewCore("MainMenu");
            builder.Register<PopupService>(Lifetime.Scoped).AsSelf().As<IPopupService>();
            builder.Register<PopupPresenter>(Lifetime.Transient);
            builder.Register<MainMenuScreenPresenter>(Lifetime.Transient);
            builder.Register<ScreenCoordinator<MainMenuScreenPresenter>>(Lifetime.Scoped)
                .WithParameter(new ScreenSource("UI/MainMenu"));
            builder.Register<SceneUIScope<MainMenuScreenPresenter>>(Lifetime.Scoped);
            builder.Register<MetaWalletPresenter>(Lifetime.Transient);
            builder.Register<CurrencyPresenter>(Lifetime.Transient);
            builder.Register<LevelSelectPresenter>(Lifetime.Transient);
            builder.Register<LevelPresenter>(Lifetime.Transient);

            builder.Register<ISceneBootstrap, MainMenuBootstrap>(Lifetime.Singleton);
            builder.Register<MainMenuStartupSteps>(Lifetime.Singleton);
            builder.Register<FlowStepsFactory>(Lifetime.Singleton);

            builder.RegisterEntryPoint<MainMenuInput>().AsSelf();
        }
    }
}
