using System;
using System.Threading;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Popups
{
    public sealed class PopupPresenter : Presenter
    {
        private readonly PopupView _view;
        private readonly ViewFactory _factory;
        private readonly Action _releaseKey;
        private readonly bool _dismissible;
        private Presenter _content;
        private bool _closing;

        public PopupPresenter(PopupView view, ViewFactory factory, Action releaseKey, bool dismissible)
        {
            _view = view;
            _factory = factory;
            _releaseKey = releaseKey;
            _dismissible = dismissible;
        }

        public void SetContent(Presenter content)
        {
            _content = content;
            AttachChild(content);
        }

        protected override async UniTask OnShowAsync(CancellationToken cancellationToken)
        {
            await _content.InitializeAndShowAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            if (_dismissible)
                _view.CloseRequested += Close;

            await _view.ShowAsync(cancellationToken);
        }

        public void Close()
        {
            if (_closing || IsDisposed)
                return;

            _closing = true;
            CloseAsync().Forget();
        }

        private async UniTask CloseAsync()
        {
            try
            {
                await _view.HideAsync(Lifetime);
            }
            finally
            {
                Dispose();
            }
        }

        protected override void OnDispose()
        {
            _releaseKey();
            _view.CloseRequested -= Close;
            _factory.Release(_view);
        }
    }
}
