using System;
using System.Threading;
using _Project.Develop.Runtime.App.MainMenu;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class LevelSelectPresenter : Presenter
    {
        private readonly LevelSelectView _view;
        private readonly LevelSelector _selector;
        private readonly Action _close;

        public LevelSelectPresenter(LevelSelectView view, LevelSelector selector, Action close)
        {
            _view = view;
            _selector = selector;
            _close = close;
        }

        protected override UniTask OnShowAsync(CancellationToken cancellationToken)
        {
            for (int level = 1; level <= _selector.LevelCount; level++)
                _view.AddLevel(level, _selector.IsOpen(level));

            _view.Selected += Select;
            _view.Back += _close;
            return UniTask.CompletedTask;
        }

        private void Select(int level) => _selector.Select(level);

        protected override void OnDispose()
        {
            _view.Selected -= Select;
            _view.Back -= _close;
        }
    }
}
