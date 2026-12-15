using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Popups
{
    public sealed class PopupView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Button _background;
        [SerializeField] private RectTransform _content;

        private Tween _animation;

        public event Action CloseRequested;
        public RectTransform Content => _content;

        private void OnEnable() => _background.onClick.AddListener(RequestClose);

        private void OnDisable()
        {
            _background.onClick.RemoveListener(RequestClose);
            _animation.Stop();
        }

        private void RequestClose() => CloseRequested?.Invoke();

        public UniTask ShowAsync(CancellationToken token)
        {
            _group.interactable = true;
            _animation = Tween.Alpha(_group, 0f, 1f, 0.2f, useUnscaledTime: true);
            return WaitAsync(_animation, token);
        }

        public void FinishOpening()
        {
            _group.interactable = false;

            if (_animation.isAlive)
                _animation.Complete();
        }

        public UniTask HideAsync(CancellationToken token)
        {
            _animation = Tween.Alpha(_group, 0f, 0.12f, useUnscaledTime: true);
            return WaitAsync(_animation, token);
        }

        private static UniTask WaitAsync(Tween animation, CancellationToken token) =>
            UniTask.WaitWhile(() => animation.isAlive, cancellationToken: token);
    }
}
