using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Utils.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Loading
{
    public sealed class LoadingScreenModel : IFlowProgress
    {
        private readonly FlowProgressLog _log;
        private readonly ReactiveVariable<string> _stage = new("Загрузка");
        private readonly ReactiveVariable<float> _progress = new();

        public LoadingScreenModel(FlowProgressLog log) => _log = log;

        public IReadOnlyVariable<string> Stage => _stage;
        public IReadOnlyVariable<float> Progress => _progress;

        public void SetStage(string text)
        {
            _stage.Value = text;
            _log.SetStage(text);
        }

        public void Report(float value)
        {
            _progress.Value = Mathf.Clamp01(value);
            _log.Report(_progress.Value);
        }
    }
}
