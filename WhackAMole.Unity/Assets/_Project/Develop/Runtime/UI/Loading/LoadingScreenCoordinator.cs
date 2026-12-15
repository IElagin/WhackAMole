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
        private State _state;
        private UniTaskCompletionSource _shown;
        private UniTaskCompletionSource _hidden;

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
            try
            {
                var view = await _views.CreateAsync<LoadingScreenView>(
                    ADDRESS, _root.LoadingScreenLayer, pool: true, cancellationToken);
                _views.Release(view);
            }
            catch
            {
                if (_root != null)
                    _root.UnblockInput();
                throw;
            }
        }

        // Each request owns a hold even if its own wait is cancelled or fails.
        public UniTask ShowAsync(CancellationToken cancellationToken)
        {
            _holds++;
            if (_state == State.Shown)
                return UniTask.CompletedTask.AttachExternalCancellation(cancellationToken);

            var shown = _shown ??= new UniTaskCompletionSource();
            Reconcile();
            return shown.Task.AttachExternalCancellation(cancellationToken);
        }

        public UniTask HideAsync()
        {
            if (_holds == 0)
                throw new InvalidOperationException("Unpaired loading screen release.");

            if (--_holds > 0 || _state == State.Hidden)
                return UniTask.CompletedTask;

            var hidden = _hidden ??= new UniTaskCompletionSource();
            Reconcile();
            return hidden.Task;
        }

        private void Reconcile()
        {
            if (_holds > 0)
            {
                // A new hold supersedes a queued hide or a fade already in progress.
                var superseded = _hidden;
                _hidden = null;
                if (_state is State.Hidden or State.Hiding)
                    ShowInternalAsync().Forget();
                superseded?.TrySetResult();
            }
            else if (_state == State.Shown)
            {
                HideInternalAsync().Forget();
            }
        }

        private async UniTask ShowInternalAsync()
        {
            _state = State.Showing;
            var shown = _shown;
            LoadingScreenView view = null;
            try
            {
                _root.BlockInput();
                var previous = _presenter;
                _presenter = null;
                previous?.Dispose();

                _model.SetStage("Загрузка");
                _model.Report(0f);
                view = await _views.CreateAsync<LoadingScreenView>(
                    ADDRESS, _root.LoadingScreenLayer, pool: true, ScopeCancellation);
                _presenter = _presenters.Create<LoadingScreenPresenter>(view);
                AttachChild(_presenter);
                await _presenter.InitializeAndShowAsync(ScopeCancellation);
                _root.LoadingBackdrop.alpha = 0f;
            }
            catch (Exception error)
            {
                if (_presenter != null)
                    _presenter.Dispose();
                else if (view != null)
                    _views.Release(view);

                _shown = null;
                FinishHidden();
                shown.TrySetException(error);
                return;
            }

            _state = State.Shown;
            _shown = null;
            shown.TrySetResult();
            // The last hold may have been released while the view was loading.
            if (_holds == 0)
                Reconcile();
        }

        private async UniTask HideInternalAsync()
        {
            _state = State.Hiding;
            var closing = _presenter;
            try
            {
                await closing.HideAndDisposeAsync(ScopeCancellation);
            }
            catch (Exception error)
            {
                if (_presenter == closing)
                    FinishHidden(error);
                return;
            }

            // A replacement may already own the same pooled view and the input lock.
            if (_presenter == closing)
                FinishHidden();
        }

        private void FinishHidden(Exception error = null)
        {
            var hidden = _hidden;
            _hidden = null;
            _presenter = null;
            _state = State.Hidden;
            if (_root != null)
                _root.UnblockInput();

            if (error == null)
                hidden?.TrySetResult();
            else
                hidden?.TrySetException(error);
        }

        private enum State
        {
            Hidden,
            Showing,
            Shown,
            Hiding,
        }
    }
}
