using System.Threading;
using Cysharp.Threading.Tasks;
using _Project.Develop.Runtime.Infrastructure.Flow;

namespace _Project.Develop.Runtime.UI.Core
{
    public sealed class ScreenSource
    {
        public readonly string Address;
        public readonly IView SceneView;

        public ScreenSource(string address) => Address = address;
        public ScreenSource(IView view) => SceneView = view;
    }

    public sealed class ScreenCoordinator<T> : ViewCoordinatorBase where T : Presenter
    {
        private readonly IViewFactory _views;
        private readonly IPresenterFactory _presenters;
        private readonly string _address;
        private readonly UIRoot _root;
        private readonly IView _sceneView;

        public ScreenCoordinator(IViewFactory views, IPresenterFactory presenters, UIRoot root,
            ScreenSource source)
        {
            _views = views;
            _presenters = presenters;
            _root = root;
            _address = source.Address;
            _sceneView = source.SceneView;
        }

        public T Screen { get; private set; }

        public override async UniTask BootstrapAsync(CancellationToken cancellationToken)
        {
            IView view = _sceneView ?? await _views.CreateAsync<ViewBase>(
                _address, _root.Screens, cancellationToken: cancellationToken);
            try
            {
                Screen = _presenters.Create<T>(view);
                AttachChild(Screen);
                await Screen.InitializeAndShowAsync(cancellationToken);
            }
            catch
            {
                if (Screen == null)
                    _views.Release(view);
                else
                    Screen.Dispose();
                throw;
            }
        }
    }

    public sealed class SceneUIScope<T> : ViewScopeService<ScreenCoordinator<T>>, IFlowStep where T : Presenter
    {
        public SceneUIScope(ScreenCoordinator<T> coordinator) : base(new[] { coordinator }) { }

        public string Name => "Activate scene UI";

        public async UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage("Подготовка интерфейса");
            await ActivateAsync(cancellationToken);
            progress.Report(1f);
        }
    }
}
