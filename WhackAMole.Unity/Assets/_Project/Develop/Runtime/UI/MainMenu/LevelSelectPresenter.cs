using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime.App.MainMenu;
using _Project.Develop.Runtime.Meta.Features.Progress;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public sealed class LevelSelectPresenter : Presenter<LevelSelectView>
    {
        private const string LEVEL_VIEW_ADDRESS = "UI/LevelView";
        private const float LEVEL_APPEAR_STAGGER = 0.12f;

        private readonly LevelSelector _selector;
        private readonly PlayerProgressService _playerProgress;
        private readonly IViewFactory _viewFactory;
        private readonly IPresenterFactory _presenterFactory;

        private readonly _Project.Develop.Runtime.Utils.Reactive.ObservableList<LevelPresenter> _levelPresenters = new();

        private bool _isSwitching;

        public LevelSelectPresenter(
            LevelSelector selector,
            PlayerProgressService playerProgress,
            IViewFactory viewFactory,
            IPresenterFactory presenterFactory)
            : base(viewFactory)
        {
            _selector = selector;
            _playerProgress = playerProgress;
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
        }

        protected override async UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            int count = _selector.LevelCount;

            for (int i = 0; i < count; i++)
            {
                int levelNumber = i + 1;

                LevelView levelView = await _viewFactory.CreateAsync<LevelView>(
                    LEVEL_VIEW_ADDRESS,
                    View.LevelsContainer,
                    pool: true,
                    cancellationToken: cancellationToken);

                LevelPresenter levelPresenter = _presenterFactory.Create<LevelPresenter>(
                    levelView,
                    new LevelPresenterParams(
                        levelNumber,
                        levelNumber < _playerProgress.CurrentLevel,
                        !_selector.IsOpen(levelNumber)));

                levelPresenter.Pressed += OnLevelPressed;

                AttachChild(levelPresenter);
                _levelPresenters.Add(levelPresenter);
            }
        }

        protected override UniTask ShowInternalAsync(CancellationToken cancellationToken)
        {
            List<UniTask> shows = new List<UniTask>(_levelPresenters.Count);

            for (int i = 0; i < _levelPresenters.Count; i++)
                shows.Add(ShowLevelAsync(
                    _levelPresenters[i],
                    i * LEVEL_APPEAR_STAGGER,
                    cancellationToken));

            return UniTask.WhenAll(shows);
        }

        protected override void DisposeInternal()
        {
            foreach (LevelPresenter levelPresenter in _levelPresenters)
                levelPresenter.Pressed -= OnLevelPressed;

            _levelPresenters.Clear();
        }

        private async UniTask ShowLevelAsync(
            Presenter levelPresenter,
            float delay,
            CancellationToken cancellationToken)
        {
            await UniTask.Delay(
                TimeSpan.FromSeconds(delay),
                DelayType.UnscaledDeltaTime,
                cancellationToken: cancellationToken);

            await levelPresenter.ShowAsync(cancellationToken);
        }

        private void OnLevelPressed(int levelNumber)
        {
            if (_isSwitching)
                return;

            _isSwitching = true;

            foreach (LevelPresenter levelPresenter in _levelPresenters)
                levelPresenter.SetInteractable(false);

            _selector.Select(levelNumber);
        }
    }
}
