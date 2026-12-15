using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Text _gold;
        [SerializeField] private Button _play;

        private const float COUNT_DURATION = 0.35f;
        private Tween _count;
        private int _shown;
        private int _target;

        public event Action PlayRequested;

        public void SetGold(int value, bool animate)
        {
            _count.Stop();

            if (!animate || !isActiveAndEnabled)
            {
                RenderGold(value);
                return;
            }

            _target = value;
            _count = Tween.Custom(this, (float)_shown, value, COUNT_DURATION,
                (view, amount) => view.RenderGold(Mathf.RoundToInt(amount)), useUnscaledTime: true)
                .OnComplete(this, view => view.RenderGold(view._target));
        }

        private void RenderGold(int value)
        {
            _shown = value;
            _gold.text = value.ToString();
        }

        private void OnEnable() => _play.onClick.AddListener(Play);

        private void OnDisable()
        {
            _count.Stop();
            _play.onClick.RemoveListener(Play);
        }

        private void Play() => PlayRequested?.Invoke();
    }
}
