using System;
using System.Threading;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.MainMenu;
using _Project.Develop.Runtime.UI.Popups;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuScreen : IDisposable
    {
        private readonly WalletService _wallet;
        private readonly LevelSelector _selector;
        private readonly UIRoot _root;
        private readonly ViewFactory _factory;
        private readonly PopupService _popups;
        private MainMenuView _view;

        public MainMenuScreen(WalletService wallet, LevelSelector selector, UIRoot root,
            ViewFactory factory, PopupService popups)
        {
            _wallet = wallet;
            _selector = selector;
            _root = root;
            _factory = factory;
            _popups = popups;
        }

        public async UniTask PrepareAsync(CancellationToken token)
        {
            _view = await _factory.CreateAsync<MainMenuView>("UI/MainMenu", _root.Screens, token);
            _view.SetGold(_wallet.Get(CurrencyId.Gold));
            _view.PlayRequested += ShowLevels;
        }

        public void ShowLevelLocked(int levelNumber) =>
            Debug.Log($"Уровень {levelNumber} закрыт: сначала пройдите предыдущий");

        private void ShowLevels() =>
            _popups.ShowAsync<LevelSelectView>("UI/Levels",
                (view, close) => new LevelSelectPresenter(view, _selector, close), dismissible: true).Forget();

        public void Dispose()
        {
            if (_view == null)
                return;

            _view.PlayRequested -= ShowLevels;
            _factory.Release(_view);
        }
    }
}
