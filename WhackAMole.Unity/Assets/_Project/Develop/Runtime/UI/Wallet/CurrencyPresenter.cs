using System;
using System.Threading;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.Utils.Reactive;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Wallet
{
    public sealed class CurrencyPresenter : Presenter
    {
        private readonly IReadOnlyVariable<int> _currency;
        private readonly Action<int, bool> _render;
        private IDisposable _subscription;
        private bool _hasValue;

        public CurrencyPresenter(IReadOnlyVariable<int> currency, Action<int, bool> render)
        {
            _currency = currency;
            _render = render;
        }

        protected override UniTask OnShowAsync(CancellationToken cancellationToken)
        {
            _subscription = _currency.Subscribe(OnCurrencyChanged);
            return UniTask.CompletedTask;
        }

        protected override void OnDispose() => _subscription?.Dispose();

        private void OnCurrencyChanged(int value)
        {
            _render(value, _hasValue);
            _hasValue = true;
        }
    }
}
