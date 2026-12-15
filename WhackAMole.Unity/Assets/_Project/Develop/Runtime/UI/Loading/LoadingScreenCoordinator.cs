using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Loading
{
    public sealed class LoadingScreenCoordinator : ILoadingScreen, IDisposable
    {
        private readonly UIRoot _root;
        private readonly LoadingScreenModel _model;
        private LoadingScreenPresenter _presenter;
        private int _holds;

        public LoadingScreenCoordinator(UIRoot root, LoadingScreenModel model)
        {
            _root = root;
            _model = model;
        }

        // The last hold can be released while the fade is still blocking the canvas.
        public bool BlocksInput => _presenter != null;

        public async UniTask ShowAsync(CancellationToken cancellationToken)
        {
            if (++_holds == 1)
            {
                _presenter?.Dispose();
                _model.SetStage("Загрузка");
                _model.Report(0f);
                _presenter = new LoadingScreenPresenter(_model, _root.Loading);
                await _presenter.InitializeAndShowAsync(CancellationToken.None);
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        public async UniTask HideAsync()
        {
            if (_holds == 0)
                throw new InvalidOperationException("Unpaired loading screen release.");

            if (--_holds > 0 || _presenter == null)
                return;

            LoadingScreenPresenter closing = _presenter;

            try
            {
                await closing.HideAsync();
            }
            catch (OperationCanceledException) when (_presenter != closing)
            {
                // A new show interrupted the fade or the root was disposed.
            }
            finally
            {
                if (_presenter == closing)
                    Dispose();
            }
        }

        public void Dispose()
        {
            LoadingScreenPresenter presenter = _presenter;
            _presenter = null;
            presenter?.Dispose();
        }
    }
}
