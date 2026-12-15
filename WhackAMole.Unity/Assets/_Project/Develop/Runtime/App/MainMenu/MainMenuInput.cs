using _Project.Develop.Runtime.App.Input;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuInput : ITickable
    {
        private readonly KeyboardInput _input;
        private readonly LevelSelector _levelSelector;
        private bool _isEnabled;

        public MainMenuInput(KeyboardInput input, LevelSelector levelSelector)
        {
            _input = input;
            _levelSelector = levelSelector;
        }

        public void Enable() => _isEnabled = true;

        public void Tick()
        {
            if (_isEnabled == false || _input.TryGetPressedNumber(out int number) == false)
                return;

            if (_levelSelector.Select(number) == LevelSelectResult.Locked)
                Debug.Log($"Уровень {number} закрыт: сначала пройдите предыдущий");
        }
    }
}
