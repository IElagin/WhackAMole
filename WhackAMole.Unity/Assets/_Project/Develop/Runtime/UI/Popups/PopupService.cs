using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Popups
{
    // One instance per UI scope, even when the canvas survives a scene change.
    public sealed class PopupService : IDisposable
    {
        private readonly Dictionary<Type, PopupPresenter> _active = new();
        private readonly CancellationTokenSource _lifetime = new();
        private readonly UIRoot _root;
        private readonly ViewFactory _factory;

        public PopupService(UIRoot root, ViewFactory factory)
        {
            _root = root;
            _factory = factory;
        }

        public async UniTask<PopupPresenter> ShowAsync<TContent, TView>(
            string address, Func<TView, Action, TContent> createContent, CancellationToken token,
            bool dismissible = true)
            where TContent : Presenter where TView : Component
        {
            Type key = typeof(TContent);

            if (_lifetime.IsCancellationRequested || !_active.TryAdd(key, null))
                return null;

            using var linked = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token, token);
            PopupPresenter popup = null;

            try
            {
                var shell = await _factory.CreateAsync<PopupView>("UI/Popup", _root.Popups, linked.Token);
                popup = new PopupPresenter(shell, _factory, () => _active.Remove(key), dismissible);
                _active[key] = popup;

                // The shell owns the instantiated content view, including failed setup.
                var view = await _factory.CreateAsync<TView>(address, shell.Content, linked.Token);
                popup.SetContent(createContent(view, popup.Close));
                await popup.InitializeAndShowAsync(linked.Token);
                return popup;
            }
            catch
            {
                if (popup == null)
                    _active.Remove(key);
                else
                    popup.Dispose();

                throw;
            }
        }

        public void Dispose()
        {
            _lifetime.Cancel();

            foreach (PopupPresenter popup in new List<PopupPresenter>(_active.Values))
                popup?.Dispose();

            _active.Clear();
            _lifetime.Dispose();
        }
    }
}
