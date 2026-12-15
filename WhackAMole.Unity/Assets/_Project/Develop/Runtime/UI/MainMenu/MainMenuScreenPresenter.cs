using System.Threading;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Popups;
using _Project.Develop.Runtime.UI.Wallet;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class MainMenuScreenPresenter : Presenter<MainMenuView>
    {
        private readonly IPresenterFactory _presenters;
        private readonly IPopupService _popups;

        public MainMenuScreenPresenter(IViewFactory views, IPresenterFactory presenters, IPopupService popups) : base(views)
        {
            _presenters = presenters;
            _popups = popups;
        }

        protected override UniTask InitializeInternalAsync(CancellationToken token)
        {
            AttachChild(_presenters.Create<MetaWalletPresenter>(View.Wallet));
            View.Play.Pressed += ShowLevels;
            return UniTask.CompletedTask;
        }

        protected override void DisposeInternal()
        {
            View.Play.Pressed -= ShowLevels;
        }

        private void ShowLevels() => OpenAsync<LevelSelectPresenter>("UI/LevelSelectionPopup").Forget();

        private async UniTask OpenAsync<T>(string address, ContentShowTiming timing = ContentShowTiming.WithOpen)
            where T : Presenter
        {
            Presenter popup = await _popups.ShowPopupAsync<T>(
                address, cancellationToken: DisposeCancellation, contentShowTiming: timing);
            if (popup != null)
                AttachChild(popup);
        }
    }
}
