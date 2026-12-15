using _Project.Develop.Runtime.UI.Common;
using _Project.Develop.Runtime.UI.Core;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Loading
{
    public sealed class LoadingScreenView : ViewBase
    {
        private const float FADE_DURATION = 0.25f;
        private const float PROGRESS_SPEED = 2f;

        [SerializeField] private CanvasGroup _curtain;
        [SerializeField] private Text _stage;
        [SerializeField] private Text _percent;
        [SerializeField] private FillerView _progressBar;

        private float _target;
        private float _shown;
        public bool IsProgressSettled => Mathf.Approximately(_target, _shown);

        public void SetStage(string stage) => _stage.text = stage;

        public void SetProgress(float progress)
        {
            _target = Mathf.Clamp01(progress);
            if (_target <= _shown)
                ApplyProgress(_target);
        }

        private void Update()
        {
            if (!IsProgressSettled)
                ApplyProgress(Mathf.MoveTowards(_shown, _target, PROGRESS_SPEED * Time.unscaledDeltaTime));
        }

        private void ApplyProgress(float value)
        {
            _shown = value;
            _progressBar.SetInstant(value);
            _percent.text = $"{Mathf.RoundToInt(value * 100f)}%";
        }

        public override void Show()
        {
            base.Show();
            _curtain.alpha = 1f;
        }

        public Sequence BuildHideAnimation() => Sequence.Create(useUnscaledTime: true)
            .Group(Tween.Alpha(_curtain, 1f, 0f, FADE_DURATION, useUnscaledTime: true));
    }
}
