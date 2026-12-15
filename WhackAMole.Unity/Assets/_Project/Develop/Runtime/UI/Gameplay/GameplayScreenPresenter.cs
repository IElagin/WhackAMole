using System.Threading;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Run;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Popups;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class GameplayScreenPresenter : Presenter
    {
        private readonly HudPresenter _hud;
        private readonly RunFinisher _finisher;
        private readonly RunEndInput _input;
        private readonly PopupService _popups;

        public GameplayScreenPresenter(HudPresenter hud, RunFinisher finisher, RunEndInput input, PopupService popups)
        {
            _hud = hud;
            _finisher = finisher;
            _input = input;
            _popups = popups;
        }

        protected override async UniTask OnShowAsync(CancellationToken cancellationToken)
        {
            AttachChild(_hud);
            await _hud.InitializeAndShowAsync(cancellationToken);
            _finisher.Finished += ShowResult;
        }

        private void ShowResult(RunResult result) => ShowResultAsync(result).Forget();

        private async UniTask ShowResultAsync(RunResult result)
        {
            PopupPresenter popup = await _popups.ShowAsync<ResultPresenter, ResultView>(
                "UI/Result", (view, _) => new ResultPresenter(view, result, _input), Lifetime, dismissible: false);

            if (popup != null)
                AttachChild(popup);
        }

        protected override void OnDispose() => _finisher.Finished -= ShowResult;
    }
}
