using System.Threading;
using _Project.Develop.Runtime.Gameplay.Run;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Popups;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class GameplayScreenPresenter : Presenter<GameplayScreenView>
    {
        private readonly IViewFactory _views;
        private readonly IPresenterFactory _presenters;
        private readonly RunFinisher _finisher;
        private readonly IPopupService _popups;

        public GameplayScreenPresenter(IViewFactory views, IPresenterFactory presenters, RunFinisher finisher,
            IPopupService popups) : base(views)
        {
            _views = views;
            _presenters = presenters;
            _finisher = finisher;
            _popups = popups;
        }

        protected override async UniTask InitializeInternalAsync(CancellationToken token)
        {
            var hud = await _views.CreateAsync<HudView>("UI/Hud", View.transform, cancellationToken: token);
            AttachChild(_presenters.Create<HudPresenter>(hud));
            _finisher.Finished += ShowResult;
        }

        private void ShowResult(RunResult result) => ShowResultAsync(result).Forget();

        private async UniTask ShowResultAsync(RunResult result)
        {
            var popup = await _popups.ShowPopupAsync<ResultPresenter>(
                "UI/ResultPopup", new ResultPresenterParams(result), DisposeCancellation);
            if (popup != null)
                AttachChild(popup);
        }

        protected override void DisposeInternal() => _finisher.Finished -= ShowResult;
    }
}
