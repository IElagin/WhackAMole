using _Project.Develop.Runtime.UI.Core;
using PrimeTween;
using UnityEngine.UI;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Common
{
    public sealed class CountView : ViewBase
    {
        private const float COUNT_DURATION = 0.4f;
        private const float PUNCH_STRENGTH = 0.2f;
        private const float PUNCH_DURATION = 0.25f;

        [SerializeField] private Text _text;
        [SerializeField] private bool _playsGainPunch;
        [SerializeField] private Transform _punchRoot;

        private string _suffix;
        private int _shown;

        public void SetGoal(int goal) => _suffix = $" / {goal}";
        private Tween _countAnimation;
        private Tween _punch;

        public void SetValue(int value)
        {
            _countAnimation.Stop();
            ApplyShown(value);
        }

        public void SetValueAnimated(int value)
        {
            if (isActiveAndEnabled == false)
            {
                SetValue(value);
                return;
            }

            _countAnimation.Stop();

            int from = _shown;

            _countAnimation = Tween.Custom(
                target: this,
                startValue: from,
                endValue: value,
                duration: COUNT_DURATION,
                onValueChange: (view, current) => view.ApplyShown(Mathf.RoundToInt(current)),
                useUnscaledTime: true);

            if (value > from)
                PlayGainPunch();
        }

        private void ApplyShown(int value)
        {
            _shown = value;
            _text.text = value.ToString() + _suffix;
        }

        private void PlayGainPunch()
        {
            if (_playsGainPunch == false)
                return;

            if (_punch.isAlive)
                _punch.Complete();

            _punch = Tween.PunchScale(_punchRoot, Vector3.one * PUNCH_STRENGTH, PUNCH_DURATION,
                useUnscaledTime: true);
        }

        private void OnDisable()
        {
            if (_countAnimation.isAlive)
                _countAnimation.Complete();

            if (_punch.isAlive)
                _punch.Complete();
        }
    }
}
