using _Project.Develop.Runtime.UI.Core;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Wallet
{
    public class MetaWalletView : ViewBase
    {
        [SerializeField] private Transform _currencyContainer;

        public Transform CurrencyContainer => _currencyContainer;
    }
}
