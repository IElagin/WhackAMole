using System;
using System.Threading;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Popups
{
    // Each scene has one modal slot. Its canvas lives longer than the scene.
    public sealed class PopupService : IDisposable
    {
        private readonly UIRoot _root;
        private readonly ViewFactory _factory;
        private readonly CancellationTokenSource _lifetime = new();

        private PopupView _shell;
        private IDisposable _content;
        private bool _reserved;
        private bool _closing;

        public PopupService(UIRoot root, ViewFactory factory)
        {
            _root = root;
            _factory = factory;
        }

        public async UniTask ShowAsync<T>(string path, Func<T, Action, IDisposable> bind, bool dismissible)
            where T : Component
        {
            if (_reserved || _lifetime.IsCancellationRequested)
                return;

            _reserved = true;
            CancellationToken token = _lifetime.Token;

            try
            {
                _shell = await _factory.CreateAsync<PopupView>("UI/Popup", _root.Popups, token);
                T view = await _factory.CreateAsync<T>(path, _shell.Content, token);

                _content = bind(view, Close);

                if (dismissible)
                    _shell.CloseRequested += Close;

                await _shell.ShowAsync(token);
                await UniTask.WaitUntil(() => _closing, cancellationToken: token);
                await _shell.HideAsync(token);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Unloading a scene can interrupt either load or animation.
            }
            finally
            {
                Release();
            }
        }

        public void Dispose()
        {
            _lifetime.Cancel();
            Release();
            _lifetime.Dispose();
        }

        private void Close()
        {
            if (_closing)
                return;

            _closing = true;
            _shell.FinishOpening();
        }

        private void Release()
        {
            _content?.Dispose();
            _content = null;

            if (_shell != null)
            {
                _shell.CloseRequested -= Close;
                _factory.Release(_shell);
                _shell = null;
            }

            _closing = false;
            _reserved = false;
        }
    }
}
