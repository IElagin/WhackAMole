using System;
using System.Threading;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Loading
{
    public sealed class LoadingScreenPresenter : Presenter
    {
        private readonly LoadingScreenModel _model;
        private readonly LoadingScreenView _view;
        private IDisposable _stage;
        private IDisposable _progress;

        public LoadingScreenPresenter(LoadingScreenModel model, LoadingScreenView view)
        {
            _model = model;
            _view = view;
        }

        protected override UniTask OnShowAsync(CancellationToken cancellationToken)
        {
            _stage = _model.Stage.Subscribe(_view.SetStage);
            _progress = _model.Progress.Subscribe(_view.SetProgress);
            _view.Show();
            return UniTask.CompletedTask;
        }

        public UniTask HideAsync() => _view.HideAsync(Lifetime);

        protected override void OnDispose()
        {
            _progress?.Dispose();
            _stage?.Dispose();
        }
    }
}
