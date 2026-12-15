using System.Threading;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Run;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class ResultPresenter : Presenter
    {
        private readonly ResultView _view;
        private readonly RunResult _result;
        private readonly RunEndInput _input;

        public ResultPresenter(ResultView view, RunResult result, RunEndInput input)
        {
            _view = view;
            _result = result;
            _input = input;
        }

        protected override UniTask OnShowAsync(CancellationToken cancellationToken)
        {
            if (_result.Won)
            {
                _view.ShowVictory(_result.Reward);
                _view.MenuRequested += _input.Confirm;
            }
            else
            {
                _view.ShowDefeat();
                _view.RetryRequested += _input.Confirm;
                _view.MenuRequested += _input.Back;
            }

            return UniTask.CompletedTask;
        }

        protected override void OnDispose()
        {
            _view.RetryRequested -= _input.Confirm;
            _view.MenuRequested -= _input.Back;
            _view.MenuRequested -= _input.Confirm;
        }
    }
}
