using _Project.Develop.Runtime.Gameplay.Levels;
using _Project.Develop.Runtime.Utils.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Run
{
    public sealed class RunSession
    {
        private readonly CurrentLevel _currentLevel;
        private readonly ReactiveVariable<int> _hits = new();
        private readonly ReactiveVariable<int> _lives = new();

        public RunSession(CurrentLevel currentLevel)
        {
            _currentLevel = currentLevel;
        }

        public IReadOnlyVariable<int> HitsVariable => _hits;
        public IReadOnlyVariable<int> LivesVariable => _lives;

        public int Hits => _hits.Value;
        public int Lives => _lives.Value;

        public int Gold { get; private set; }

        public int RequiredHits => _currentLevel.Config.RequiredHits;

        public bool HasRequiredHits => Hits >= RequiredHits;

        public bool HasLives => Lives > 0;

        public void Reset()
        {
            _hits.Value = 0;
            Gold = 0;
            _lives.Value = _currentLevel.Config.Lives;
        }

        public void AddHit()
        {
            Gold += _currentLevel.Config.GoldPerHit;
            _hits.Value++;
        }

        public void LoseLife() => _lives.Value--;
    }
}
