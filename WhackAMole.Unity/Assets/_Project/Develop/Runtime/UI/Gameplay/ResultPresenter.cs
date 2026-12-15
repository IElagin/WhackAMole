using System;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Run;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class ResultPresenter : IDisposable
    {
        private readonly ResultView _view;
        private readonly RunEndInput _input;

        public ResultPresenter(ResultView view, RunResult result, RunEndInput input)
        {
            _view = view;
            _input = input;

            if (result.Won)
            {
                view.ShowVictory(result.Reward);
                view.MenuRequested += input.Confirm;
            }
            else
            {
                view.ShowDefeat();
                view.RetryRequested += input.Confirm;
                view.MenuRequested += input.Back;
            }
        }

        public void Dispose()
        {
            _view.RetryRequested -= _input.Confirm;
            _view.MenuRequested -= _input.Back;
            _view.MenuRequested -= _input.Confirm;
        }
    }
}
