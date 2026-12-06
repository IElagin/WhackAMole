using System;
using _Project.Develop.Runtime.Infrastructure.DataManagement;
using Newtonsoft.Json;

namespace _Project.Develop.Runtime.Meta.SaveData
{
    public sealed class PlayerData : ISaveData
    {
        [JsonRequired] public WalletData Wallet;
        [JsonRequired] public ProgressData Progress;

        public static PlayerData CreateNew(int startingGold) => new()
        {
            Wallet = new WalletData { Balances = new BalancesData { Gold = startingGold } },
            Progress = new ProgressData { HighestUnlockedLevel = 1 },
        };

        public void Validate()
        {
            if (Wallet.Balances.Gold < 0 || Progress.HighestUnlockedLevel < 1)
                throw new FormatException("Неверная сумма золота или номер открытого уровня.");
        }
    }

    public sealed class WalletData
    {
        [JsonRequired] public BalancesData Balances;
    }

    public sealed class BalancesData
    {
        [JsonRequired] public int Gold;
    }

    public sealed class ProgressData
    {
        [JsonRequired] public int HighestUnlockedLevel;
    }
}
