using _Project.Develop.Runtime.UI.Loading;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Core
{
    public sealed class UIRoot : MonoBehaviour
    {
        [SerializeField] private RectTransform _screens;
        [SerializeField] private RectTransform _popups;
        [SerializeField] private LoadingScreenView _loading;

        public RectTransform Screens => _screens;
        public RectTransform Popups => _popups;
        public LoadingScreenView Loading => _loading;
    }
}
