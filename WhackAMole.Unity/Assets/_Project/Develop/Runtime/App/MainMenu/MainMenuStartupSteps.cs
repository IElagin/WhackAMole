using System.Collections.Generic;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.MainMenu;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuStartupSteps
    {
        private readonly FlowStepsFactory _factory;

        public MainMenuStartupSteps(FlowStepsFactory factory)
        {
            _factory = factory;
        }

        public IReadOnlyList<FlowStep> Build() => new[]
        {
            new FlowStep(_factory.Create<ScreenCoordinator<MainMenuScreenPresenter>>()),
        };
    }
}
