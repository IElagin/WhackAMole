using _Project.Develop.Runtime.UI.Core;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class LevelPresenterParams : IPresenterParams
    {
        public readonly int LevelNumber;
        public readonly bool IsPassed;
        public readonly bool IsLocked;

        public LevelPresenterParams(int levelNumber, bool isPassed, bool isLocked)
        {
            LevelNumber = levelNumber;
            IsPassed = isPassed;
            IsLocked = isLocked;
        }
    }
}
