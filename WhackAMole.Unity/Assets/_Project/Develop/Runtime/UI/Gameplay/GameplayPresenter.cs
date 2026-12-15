using System;
using System.Threading;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.Run;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Popups;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class GameplayPresenter : IDisposable
    {
        private readonly CurrentLevel _level;
        private readonly RunSession _session;
        private readonly RunFinisher _finisher;
        private readonly RunEndInput _input;
        private readonly PopupService _popups;
        private readonly UIRoot _root;
        private readonly ViewFactory _factory;
        private HudView _hud;

        public GameplayPresenter(CurrentLevel level, RunSession session, RunFinisher finisher,
            RunEndInput input, PopupService popups, UIRoot root, ViewFactory factory)
        {
            _level = level;
            _session = session;
            _finisher = finisher;
            _input = input;
            _popups = popups;
            _root = root;
            _factory = factory;
        }

        public async UniTask PrepareAsync(CancellationToken token)
        {
            _hud = await _factory.CreateAsync<HudView>("UI/Hud", _root.Screens, token);
            _hud.gameObject.SetActive(false);
        }

        public void Run()
        {
            LevelConfig config = _level.Config;
            _hud.Initialize(_level.Number, config.Rows * config.Columns, _session.Hits, _session.RequiredHits, _session.Lives);
            _session.HitsChanged += _hud.AnimateHits;
            _session.LivesChanged += _hud.SetLives;
            _finisher.Finished += ShowResult;
            _hud.gameObject.SetActive(true);
        }

        private void ShowResult(RunResult result) =>
            _popups.ShowAsync<ResultView>("UI/Result",
                (view, _) => new ResultPresenter(view, result, _input), dismissible: false).Forget();

        public void Dispose()
        {
            _finisher.Finished -= ShowResult;

            if (_hud == null)
                return;

            _session.HitsChanged -= _hud.AnimateHits;
            _session.LivesChanged -= _hud.SetLives;
            _factory.Release(_hud);
        }
    }
}
