using System.Threading;
using _Project.Develop.Runtime.App.MainMenu;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Popups;
using _Project.Develop.Runtime.UI.Wallet;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class MainMenuScreenPresenter : Presenter
    {
        private readonly WalletService _wallet;
        private readonly LevelSelector _selector;
        private readonly UIRoot _root;
        private readonly ViewFactory _factory;
        private readonly PopupService _popups;
        private MainMenuView _view;

        public MainMenuScreenPresenter(WalletService wallet, LevelSelector selector, UIRoot root,
            ViewFactory factory, PopupService popups)
        {
            _wallet = wallet;
            _selector = selector;
            _root = root;
            _factory = factory;
            _popups = popups;
        }

        protected override async UniTask OnShowAsync(CancellationToken cancellationToken)
        {
            _view = await _factory.CreateAsync<MainMenuView>("UI/MainMenu", _root.Screens, cancellationToken);
            var currency = new CurrencyPresenter(_wallet.GetVariable(CurrencyId.Gold), _view.SetGold);
            AttachChild(currency);
            await currency.InitializeAndShowAsync(cancellationToken);
            _view.PlayRequested += ShowLevels;
        }

        private void ShowLevels() => ShowLevelsAsync().Forget();

        private async UniTask ShowLevelsAsync()
        {
            PopupPresenter popup = await _popups.ShowAsync<LevelSelectPresenter, LevelSelectView>(
                "UI/Levels", (view, close) => new LevelSelectPresenter(view, _selector, close), Lifetime);

            if (popup != null)
                AttachChild(popup);
        }

        protected override void OnDispose()
        {
            if (_view == null)
                return;

            _view.PlayRequested -= ShowLevels;
            _factory.Release(_view);
        }
    }
}
