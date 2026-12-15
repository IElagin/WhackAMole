using _Project.Develop.Runtime.UI.Core;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Common
{
    public sealed class ButtonView : ViewBase
    {
        public event Action Pressed;

        [SerializeField] private Button _button;

        public void SetInteractable(bool isInteractable) => _button.interactable = isInteractable;

        private void Awake() => _button.onClick.AddListener(OnButtonClicked);

        private void OnButtonClicked() => Pressed?.Invoke();
    }
}
