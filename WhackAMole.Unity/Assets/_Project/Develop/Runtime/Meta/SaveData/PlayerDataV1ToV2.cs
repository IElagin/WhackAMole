using System;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Serializer.Migrations;
using Newtonsoft.Json.Linq;

namespace _Project.Develop.Runtime.Meta.SaveData
{
    public sealed class PlayerDataV1ToV2 : ISaveMigration
    {
        public Type DataType => typeof(PlayerData);
        public int FromVersion => 1;

        public void Migrate(JObject data)
        {
            if (data["Wallet"] is not JObject wallet || wallet["Gold"]?.Type != JTokenType.Integer)
                throw new FormatException("В сохранении версии 1 отсутствует Wallet.Gold.");

            wallet["Balances"] = new JObject { ["Gold"] = wallet["Gold"] };
            wallet.Remove("Gold");
        }
    }
}
