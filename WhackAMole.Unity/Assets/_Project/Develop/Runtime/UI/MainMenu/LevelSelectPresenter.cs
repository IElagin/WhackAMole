using System;
using _Project.Develop.Runtime.App.MainMenu;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class LevelSelectPresenter : IDisposable
    {
        private readonly LevelSelectView _view;
        private readonly LevelSelector _selector;
        private readonly Action _close;

        public LevelSelectPresenter(LevelSelectView view, LevelSelector selector, Action close)
        {
            _view = view;
            _selector = selector;
            _close = close;

            for (int level = 1; level <= selector.LevelCount; level++)
                view.AddLevel(level, selector.IsOpen(level));

            view.Selected += Select;
            view.Back += close;
        }

        private void Select(int level) => _selector.Select(level);

        public void Dispose()
        {
            _view.Selected -= Select;
            _view.Back -= _close;
        }
    }
}
