using System.Threading;
using Cysharp.Threading.Tasks;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Loading
{
    public sealed class LoadingScreenView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _curtain;
        [SerializeField] private CanvasGroup _interface;
        [SerializeField] private Text _stage;
        [SerializeField] private Text _percent;
        [SerializeField] private RectTransform _fill;

        private Tween _fade;

        public void SetStage(string stage) => _stage.text = stage;

        public void SetProgress(float progress)
        {
            _fill.anchorMax = new Vector2(progress, 1f);
            _percent.text = $"{Mathf.RoundToInt(progress * 100f)}%";
        }

        public void Show()
        {
            _fade.Stop();
            _interface.interactable = false;
            _curtain.blocksRaycasts = true;
            _curtain.alpha = 1f;
            EventSystem.current?.SetSelectedGameObject(null);
        }

        public async UniTask HideAsync(CancellationToken token)
        {
            Tween fade = _fade = Tween.Alpha(_curtain, 0f, 0.18f, useUnscaledTime: true);
            await UniTask.WaitWhile(() => fade.isAlive, cancellationToken: token);
            token.ThrowIfCancellationRequested();

            // Keep the graphic registered for raycasts in the very frame of the next Show.
            if (_curtain.alpha == 0f)
            {
                _curtain.blocksRaycasts = false;
                _interface.interactable = true;
            }
        }

        private void OnDisable() => _fade.Stop();
    }
}
