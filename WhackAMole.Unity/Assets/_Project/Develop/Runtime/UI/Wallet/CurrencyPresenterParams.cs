using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.Utils.Reactive;

namespace _Project.Develop.Runtime.UI.Wallet
{
    public sealed class CurrencyPresenterParams : IPresenterParams
    {
        public readonly CurrencyId Currency;
        public readonly IReadOnlyVariable<int> Amount;

        public CurrencyPresenterParams(CurrencyId currency, IReadOnlyVariable<int> amount)
        {
            Currency = currency;
            Amount = amount;
        }
    }
}
