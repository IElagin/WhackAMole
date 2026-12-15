using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Text _gold;
        [SerializeField] private Button _play;

        public event Action PlayRequested;

        public void SetGold(int gold) => _gold.text = gold.ToString();

        private void OnEnable() => _play.onClick.AddListener(Play);
        private void OnDisable() => _play.onClick.RemoveListener(Play);
        private void Play() => PlayRequested?.Invoke();
    }
}
