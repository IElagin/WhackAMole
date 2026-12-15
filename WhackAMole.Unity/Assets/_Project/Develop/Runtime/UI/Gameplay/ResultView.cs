using _Project.Develop.Runtime.UI.Core;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class ResultView : ViewBase
    {
        [SerializeField] private Text _title;
        [SerializeField] private Text _summary;
        [SerializeField] private Button _retry;
        [SerializeField] private Button _menu;

        public event Action RetryRequested;
        public event Action MenuRequested;

        public void ShowVictory(int reward)
        {
            _title.text = "Победа!";
            _summary.text = $"+{reward} золота";
            _retry.gameObject.SetActive(false);
        }

        public void ShowDefeat()
        {
            _title.text = "Поражение";
            _summary.text = "Жизни закончились";
            _retry.gameObject.SetActive(true);
        }

        private void OnEnable()
        {
            _retry.onClick.AddListener(Retry);
            _menu.onClick.AddListener(Menu);
        }

        private void OnDisable()
        {
            _retry.onClick.RemoveListener(Retry);
            _menu.onClick.RemoveListener(Menu);
        }

        private void Retry() => RetryRequested?.Invoke();
        private void Menu() => MenuRequested?.Invoke();
    }
}
