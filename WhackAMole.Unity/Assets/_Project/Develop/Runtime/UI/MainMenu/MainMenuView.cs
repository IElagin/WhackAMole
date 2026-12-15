using UnityEngine;
using _Project.Develop.Runtime.UI.Common;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Wallet;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class MainMenuView : ViewBase
    {
        [SerializeField] private MetaWalletView _wallet;
        [SerializeField] private ButtonView _playButton;

        public MetaWalletView Wallet => _wallet;
        public ButtonView Play => _playButton;
    }
}
