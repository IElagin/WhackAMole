using System;
using System.Threading;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.Run;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class HudPresenter : Presenter
    {
        private readonly CurrentLevel _level;
        private readonly RunSession _session;
        private readonly GameplayRunLoop _loop;
        private readonly UIRoot _root;
        private readonly ViewFactory _factory;

        private HudView _view;
        private IDisposable _hits;
        private IDisposable _lives;
        private bool _hasHits;

        public HudPresenter(CurrentLevel level, RunSession session, GameplayRunLoop loop, UIRoot root, ViewFactory factory)
        {
            _level = level;
            _session = session;
            _loop = loop;
            _root = root;
            _factory = factory;
        }

        protected override async UniTask OnShowAsync(CancellationToken cancellationToken)
        {
            _view = await _factory.CreateAsync<HudView>("UI/Hud", _root.Screens, cancellationToken);
            _view.Hide();
            _loop.Started += OnRunStarted;
        }

        // PlayingRunState resets the session during Enter. Subscribe only after it returns.
        private void OnRunStarted()
        {
            LevelConfig config = _level.Config;
            _view.Initialize(_level.Number, config.Rows * config.Columns, _session.RequiredHits);
            _hits = _session.HitsVariable.Subscribe(OnHitsChanged);
            _lives = _session.LivesVariable.Subscribe(_view.SetLives);
            _view.Show();
        }

        private void OnHitsChanged(int value)
        {
            _view.SetHits(value, _hasHits);
            _hasHits = true;
        }

        protected override void OnDispose()
        {
            _loop.Started -= OnRunStarted;
            _hits?.Dispose();
            _lives?.Dispose();
            _factory.Release(_view);
        }
    }
}
