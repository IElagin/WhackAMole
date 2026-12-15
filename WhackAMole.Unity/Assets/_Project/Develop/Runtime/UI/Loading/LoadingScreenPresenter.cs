using System;
using System.Threading;
using _Project.Develop.Runtime.UI.Common;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;
using PrimeTween;

namespace _Project.Develop.Runtime.UI.Loading
{
    public sealed class LoadingScreenPresenter : Presenter<LoadingScreenView>
    {
        private readonly LoadingScreenModel _model;
        private IDisposable _stage;
        private IDisposable _progress;
        private Sequence _currentAnimation;

        public LoadingScreenPresenter(IViewFactory views, LoadingScreenModel model) : base(views) => _model = model;

        protected override UniTask InitializeInternalAsync(CancellationToken token)
        {
            _stage = _model.Stage.Subscribe(View.SetStage);
            _progress = _model.Progress.Subscribe(View.SetProgress);
            return UniTask.CompletedTask;
        }

        protected override async UniTask HideInternalAsync(CancellationToken token)
        {
            await UniTask.WaitUntil(() => View.IsProgressSettled, cancellationToken: token);
            _currentAnimation = View.BuildHideAnimation();
            await _currentAnimation.ToUniTask(cancellationToken: token);
        }

        protected override void DisposeInternal()
        {
            _progress?.Dispose();
            _stage?.Dispose();
            if (_currentAnimation.isAlive)
                _currentAnimation.Complete();
        }
    }
}
