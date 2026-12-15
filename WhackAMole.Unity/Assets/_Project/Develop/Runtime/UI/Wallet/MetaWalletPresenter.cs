using System.Threading;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Common;
using _Project.Develop.Runtime.Meta.Features.Economy;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Wallet
{
    public sealed class MetaWalletPresenter : Presenter<MetaWalletView>
    {
        private const string CURRENCY_CHIP_ADDRESS = "UI/MetaCurrencyChip";

        private readonly WalletService _wallet;
        private readonly IViewFactory _viewFactory;
        private readonly IPresenterFactory _presenterFactory;

        public MetaWalletPresenter(
            WalletService wallet,
            IViewFactory viewFactory,
            IPresenterFactory presenterFactory)
            : base(viewFactory)
        {
            _wallet = wallet;
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
        }

        protected override async UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            foreach (CurrencyId currency in _wallet.Currencies)
            {
                ResourceView chipView = await _viewFactory.CreateAsync<ResourceView>(
                    CURRENCY_CHIP_ADDRESS,
                    View.CurrencyContainer,
                    pool: true,
                    cancellationToken: cancellationToken);

                AttachChild(_presenterFactory.Create<CurrencyPresenter>(
                    chipView,
                    new CurrencyPresenterParams(currency, _wallet.GetVariable(currency))));
            }
        }
    }
}
