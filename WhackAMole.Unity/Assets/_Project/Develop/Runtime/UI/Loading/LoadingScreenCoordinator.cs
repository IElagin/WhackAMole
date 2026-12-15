using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.UI.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Loading
{
    public sealed class LoadingScreenCoordinator : ILoadingScreen
    {
        private readonly LoadingScreenView _view;
        private readonly FlowProgressLog _log;
        private int _holds;

        public LoadingScreenCoordinator(UIRoot root, FlowProgressLog log)
        {
            _view = root.Loading;
            _log = log;
        }

        public bool BlocksInput { get; private set; }

        public UniTask ShowAsync(CancellationToken token)
        {
            if (++_holds == 1)
            {
                BlocksInput = true;
                _view.Show();
            }

            return token.IsCancellationRequested ? UniTask.FromCanceled(token) : UniTask.CompletedTask;
        }

        public async UniTask HideAsync()
        {
            if (_holds == 0)
                throw new InvalidOperationException("Unpaired loading screen release.");

            if (--_holds != 0)
                return;

            try
            {
                if (_view != null && _view.isActiveAndEnabled)
                    await _view.HideAsync();
            }
            finally
            {
                BlocksInput = _holds > 0;
            }
        }

        public void SetStage(string text)
        {
            _log.SetStage(text);
            _view.SetStage(text);
        }

        public void Report(float progress)
        {
            _log.Report(progress);
            _view.SetProgress(Mathf.Clamp01(progress));
        }
    }
}
