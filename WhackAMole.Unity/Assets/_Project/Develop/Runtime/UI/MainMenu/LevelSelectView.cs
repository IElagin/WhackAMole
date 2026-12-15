using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class LevelSelectView : MonoBehaviour
    {
        [SerializeField] private Button _template;
        [SerializeField] private Button _back;

        public event Action<int> Selected;
        public event Action Back;

        public void AddLevel(int number, bool available)
        {
            Button button = Instantiate(_template, _template.transform.parent);
            button.name = $"Level{number}";
            button.GetComponentInChildren<Text>(true).text = available
                ? $"Уровень {number}"
                : $"Уровень {number}    ·    Закрыт";
            button.interactable = available;
            button.onClick.AddListener(() => Selected?.Invoke(number));
            button.gameObject.SetActive(true);
        }

        private void OnEnable() => _back.onClick.AddListener(RequestBack);
        private void OnDisable() => _back.onClick.RemoveListener(RequestBack);
        private void RequestBack() => Back?.Invoke();
    }
}
