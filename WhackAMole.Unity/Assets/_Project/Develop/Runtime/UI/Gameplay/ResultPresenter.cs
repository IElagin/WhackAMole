using System.Threading;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Run;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class ResultPresenterParams : IPresenterParams
    {
        public readonly RunResult Result;
        public ResultPresenterParams(RunResult result) => Result = result;
    }

    public sealed class ResultPresenter : Presenter<ResultView, ResultPresenterParams>
    {
        private readonly RunEndInput _input;

        public ResultPresenter(IViewFactory views, RunEndInput input) : base(views) => _input = input;

        protected override UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            if (Params.Result.Won)
            {
                View.ShowVictory(Params.Result.Reward);
                View.MenuRequested += _input.Confirm;
            }
            else
            {
                View.ShowDefeat();
                View.RetryRequested += _input.Confirm;
                View.MenuRequested += _input.Back;
            }

            return UniTask.CompletedTask;
        }

        protected override void DisposeInternal()
        {
            View.RetryRequested -= _input.Confirm;
            View.MenuRequested -= _input.Back;
            View.MenuRequested -= _input.Confirm;
        }
    }
}
