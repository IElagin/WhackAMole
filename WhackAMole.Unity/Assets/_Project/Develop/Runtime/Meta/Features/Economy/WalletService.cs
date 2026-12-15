using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Meta.SaveData;
using _Project.Develop.Runtime.Utils.Reactive;

namespace _Project.Develop.Runtime.Meta.Features.Economy
{
    public sealed class WalletService : IDataHandler<PlayerData>
    {
        private readonly Dictionary<CurrencyId, ReactiveVariable<int>> _amounts = new();

        public WalletService()
        {
            foreach (CurrencyId currency in Enum.GetValues(typeof(CurrencyId)))
                _amounts[currency] = new ReactiveVariable<int>();
        }

        public IEnumerable<CurrencyId> Currencies => _amounts.Keys;

        public int Get(CurrencyId currency) => _amounts[currency].Value;

        public IReadOnlyVariable<int> GetVariable(CurrencyId currency) => _amounts[currency];

        public bool CanAfford(CurrencyId currency, int amount)
        {
            ValidateAmount(amount);

            return Get(currency) >= amount;
        }

        public void Add(CurrencyId currency, int amount)
        {
            ValidateAmount(amount);

            _amounts[currency].Value = Get(currency) + amount;
        }

        public void Spend(CurrencyId currency, int amount)
        {
            if (TrySpend(currency, amount) == false)
                throw new InvalidOperationException($"Not enough {currency}: {Get(currency)} < {amount}");
        }

        public bool TrySpend(CurrencyId currency, int amount)
        {
            if (CanAfford(currency, amount) == false)
                return false;

            _amounts[currency].Value = Get(currency) - amount;

            return true;
        }

        private static void ValidateAmount(int amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");
        }

        public void ReadFrom(PlayerData data) => _amounts[CurrencyId.Gold].Value = data.Wallet.Balances.Gold;

        public void WriteTo(PlayerData data) => data.Wallet.Balances.Gold = Get(CurrencyId.Gold);
    }
}
