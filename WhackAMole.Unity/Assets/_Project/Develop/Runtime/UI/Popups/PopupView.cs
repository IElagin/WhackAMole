using System;
using _Project.Develop.Runtime.UI.Common;
using _Project.Develop.Runtime.UI.Core;
using PrimeTween;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Popups
{
    public sealed class PopupView : ViewBase
    {
        public event Action CloseRequested;

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Transform _body;
        [SerializeField] private ViewBase _contentView;
        [SerializeField] private ButtonView _closeButton;
        [SerializeField] private ButtonView _anticlicker;
        [SerializeField] private PopupAnimationType _openAnimation;
        [SerializeField] private PopupAnimationType _closeAnimation;
        [SerializeField] private CanvasGroup _anticlickerCanvasGroup;
        [SerializeField] private AnticlickerAnimationType _anticlickerAnimation;

        public IView ContentView => _contentView;

        public void SetCloseInteractable(bool isInteractable)
        {
            _group.interactable = isInteractable;
            if (_closeButton != null)
                _closeButton.SetInteractable(isInteractable);

            if (_anticlicker != null)
                _anticlicker.SetInteractable(isInteractable);
        }

        public override void Show()
        {
            _group.alpha = 1f;
            base.Show();
        }

        public Sequence BuildOpenAnimation()
        {
            Sequence open = PopupAnimationCreator.BuildOpen(_body, _openAnimation);

            if (_anticlickerCanvasGroup != null)
                open.Group(PopupAnimationCreator.BuildAnticlickerOpen(_anticlickerCanvasGroup, _anticlickerAnimation));

            return open;
        }

        public Sequence BuildCloseAnimation()
        {
            Sequence close = PopupAnimationCreator.BuildClose(_body, _closeAnimation);

            if (_anticlickerCanvasGroup != null)
                close.Group(PopupAnimationCreator.BuildAnticlickerClose(_anticlickerCanvasGroup, _anticlickerAnimation));

            return close;
        }

        private void Awake()
        {
            if (_closeButton != null)
                _closeButton.Pressed += OnCloseSourcePressed;

            if (_anticlicker != null)
                _anticlicker.Pressed += OnCloseSourcePressed;
        }

        private void OnCloseSourcePressed() => CloseRequested?.Invoke();
    }
}
