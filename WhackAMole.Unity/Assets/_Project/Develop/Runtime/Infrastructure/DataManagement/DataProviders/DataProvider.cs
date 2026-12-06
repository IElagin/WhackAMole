using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.DataProviders
{
    public sealed class DataProvider<TData> : IDataProvider where TData : ISaveData
    {
        private readonly SaveLoadService _saveLoadService;
        private readonly IReadOnlyList<IDataHandler<TData>> _handlers;

        private readonly Func<TData> _createNew;
        private TData _data;
        private bool _isLoaded;

        public DataProvider(SaveLoadService saveLoadService, IReadOnlyList<IDataHandler<TData>> handlers, Func<TData> createNew)
        {
            _saveLoadService = saveLoadService;
            _handlers = handlers;
            _createNew = createNew;
        }

        public async UniTask LoadAsync(CancellationToken cancellationToken)
        {
            _isLoaded = false;
            (bool isLoaded, TData loadedData) = await _saveLoadService.TryLoadAsync<TData>(cancellationToken);

            _data = isLoaded ? loadedData : _createNew();
            PushToHandlers();
            _isLoaded = true;
        }

        public UniTask SaveAsync()
        {
            if (_isLoaded == false)
                return UniTask.CompletedTask;

            PullFromHandlers();

            return _saveLoadService.SaveAsync(_data);
        }

        private void PushToHandlers()
        {
            foreach (IDataHandler<TData> handler in _handlers)
                handler.ReadFrom(_data);
        }

        private void PullFromHandlers()
        {
            foreach (IDataHandler<TData> handler in _handlers)
                handler.WriteTo(_data);
        }
    }
}
