using System;
using System.Threading;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.Run;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class HudPresenter : Presenter<HudView>
    {
        private readonly CurrentLevel _level;
        private readonly RunSession _session;
        private readonly GameplayRunLoop _loop;
        private IDisposable _hits;
        private IDisposable _lives;

        public HudPresenter(CurrentLevel level, RunSession session, GameplayRunLoop loop, IViewFactory factory)
            : base(factory)
        {
            _level = level;
            _session = session;
            _loop = loop;
        }

        protected override UniTask InitializeInternalAsync(CancellationToken token)
        {
            _loop.Started += OnRunStarted;
            return UniTask.CompletedTask;
        }

        // PlayingRunState resets the session during Enter. Subscribe only after it returns.
        private void OnRunStarted()
        {
            LevelConfig config = _level.Config;
            View.Initialize(_level.Number, config.Rows * config.Columns, _session.RequiredHits);
            _hits = _session.HitsVariable.Subscribe(View.SetHits);
            _lives = _session.LivesVariable.Subscribe(View.SetLives);
            View.BeginRun();
        }

        protected override void DisposeInternal()
        {
            _loop.Started -= OnRunStarted;
            _hits?.Dispose();
            _lives?.Dispose();
        }
    }
}
