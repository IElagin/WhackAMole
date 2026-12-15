using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private Text _level;
        [SerializeField] private Text _hits;
        [SerializeField] private Text _lives;
        [SerializeField] private Text _keys;

        private Tween _counter;
        private int _shown;
        private int _target;
        private int _required;

        public void Initialize(int level, int holes, int hits, int required, int lives)
        {
            _level.text = $"Уровень {level}";
            _keys.text = $"Лунки   1–{holes}     ·     Слева направо, сверху вниз";
            _required = required;
            SetLives(lives);
            DrawHits(hits);
        }

        public void SetLives(int lives) => _lives.text = lives.ToString();

        public void AnimateHits(int hits)
        {
            _counter.Stop();
            _target = hits;
            _counter = Tween.Custom(this, (float)_shown, hits, 0.35f,
                (view, value) => view.DrawHits(Mathf.RoundToInt(value)), useUnscaledTime: true)
                .OnComplete(this, view => view.DrawHits(view._target));
        }

        private void DrawHits(int value)
        {
            _shown = value;
            _hits.text = $"{value} / {_required}";
        }

        private void OnDisable() => _counter.Stop();
    }
}
