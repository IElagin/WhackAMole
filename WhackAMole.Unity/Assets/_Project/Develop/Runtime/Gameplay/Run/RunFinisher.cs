using System;
using _Project.Develop.Runtime.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.Moles;
using _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using _Project.Develop.Runtime.Meta.SaveData;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Gameplay.Run
{
    public sealed class RunFinisher
    {
        private readonly WalletService _wallet;
        private readonly PlayerProgressService _playerProgress;
        private readonly CurrentLevel _currentLevel;
        private readonly GameplayConsole _console;
        private readonly MoleField _field;
        private readonly DataProvider<PlayerData> _playerData;

        public RunFinisher(
            DataProvider<PlayerData> playerData,
            WalletService wallet,
            PlayerProgressService playerProgress,
            CurrentLevel currentLevel,
            GameplayConsole console,
            MoleField field)
        {
            _playerData = playerData;
            _wallet = wallet;
            _playerProgress = playerProgress;
            _currentLevel = currentLevel;
            _console = console;
            _field = field;
        }

        public event Action<RunResult> Finished;

        public void Win(int runGold)
        {
            _field.HideAll();

            if (runGold > 0)
                _wallet.Add(CurrencyId.Gold, runGold);

            _playerProgress.CompleteLevel(_currentLevel.Number);
            _playerData.SaveAsync().Forget();

            _console.Victory(_currentLevel.Number, runGold, _wallet.Get(CurrencyId.Gold));
            Finished?.Invoke(new RunResult(true, runGold));
        }

        public void Lose(int runGold)
        {
            _field.HideAll();

            _console.Defeat(runGold);
            Finished?.Invoke(new RunResult(false, 0));
        }
    }
}
