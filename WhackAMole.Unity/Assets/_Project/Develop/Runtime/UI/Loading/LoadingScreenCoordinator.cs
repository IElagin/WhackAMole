using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Loading
{
    public sealed class LoadingScreenCoordinator : ViewCoordinatorBase, ILoadingScreen
    {
        private const string ADDRESS = "UI/MainLoadingScreen";
        private readonly IViewFactory _views;
        private readonly UIRoot _root;
        private readonly LoadingScreenModel _model;
        private readonly IPresenterFactory _presenters;
        private LoadingScreenPresenter _presenter;
        private int _holds;

        public LoadingScreenCoordinator(UIRoot root, LoadingScreenModel model, IPresenterFactory presenters, IViewFactory views)
        {
            _views = views;
            _root = root;
            _model = model;
            _presenters = presenters;
        }

        public bool BlocksInput => _root.LoadingBackdrop.blocksRaycasts;

        public override async UniTask BootstrapAsync(CancellationToken cancellationToken)
        {
            // Warm the global pool before reading configs. The permanent backdrop handles the first frame.
            _root.BlockInput();
            var view = await _views.CreateAsync<LoadingScreenView>(
                ADDRESS, _root.LoadingScreenLayer, pool: true, cancellationToken);
            _views.Release(view);
        }

        public async UniTask ShowAsync(CancellationToken cancellationToken)
        {
            if (++_holds == 1)
            {
                // A new hold may arrive while the previous fade is still running.
                _root.BlockInput();
                _presenter?.Dispose();
                _model.SetStage("Загрузка");
                _model.Report(0f);
                var view = await _views.CreateAsync<LoadingScreenView>(
                    ADDRESS, _root.LoadingScreenLayer, pool: true, ScopeCancellation);
                _presenter = _presenters.Create<LoadingScreenPresenter>(view);
                AttachChild(_presenter);
                await _presenter.InitializeAndShowAsync(ScopeCancellation);
                _root.LoadingBackdrop.alpha = 0f;
            }
            cancellationToken.ThrowIfCancellationRequested();
        }

        public async UniTask HideAsync()
        {
            if (_holds == 0)
                throw new InvalidOperationException("Unpaired loading screen release.");

            if (--_holds > 0 || _presenter == null)
                return;

            var closing = _presenter;
            try
            {
                await closing.HideAndDisposeAsync(ScopeCancellation);
            }
            catch (OperationCanceledException) when (_presenter != closing || ScopeCancellation.IsCancellationRequested)
            {
                // Superseded fade or application shutdown.
            }
            finally
            {
                if (_presenter == closing)
                {
                    _presenter = null;
                    if (_root != null)
                        _root.UnblockInput();
                }
            }
        }
    }
}
