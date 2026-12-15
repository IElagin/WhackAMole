using UnityEngine;
using UnityEngine.EventSystems;

namespace _Project.Develop.Runtime.UI.Core
{
    public sealed class UIRoot : MonoBehaviour
    {
        [SerializeField] private RectTransform _worldTrackedLayer;
        [SerializeField] private RectTransform _screens;
        [SerializeField] private RectTransform _popupLayer;
        [SerializeField] private RectTransform _loadingScreenLayer;
        [SerializeField] private RectTransform _errorPopupLayer;
        [SerializeField] private CanvasGroup _loadingBackdrop;
        [SerializeField] private CanvasGroup _interface;

        public RectTransform WorldTrackedLayer => _worldTrackedLayer;
        public RectTransform Screens => _screens;
        public RectTransform PopupLayer => _popupLayer;
        public RectTransform LoadingScreenLayer => _loadingScreenLayer;
        public RectTransform ErrorPopupLayer => _errorPopupLayer;
        public CanvasGroup LoadingBackdrop => _loadingBackdrop;

        public void BlockInput()
        {
            _interface.interactable = false;
            _loadingBackdrop.blocksRaycasts = true;
            _loadingBackdrop.alpha = 1f;
            EventSystem.current?.SetSelectedGameObject(null);
        }

        public void UnblockInput()
        {
            // Keep the graphic registered. A re-enabled graphic waits until the next render for raycasts.
            _loadingBackdrop.alpha = 0f;
            _loadingBackdrop.blocksRaycasts = false;
            _interface.interactable = true;
        }
    }
}
