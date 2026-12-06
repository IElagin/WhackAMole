using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Keys;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Repository;
using _Project.Develop.Runtime.Infrastructure.DataManagement.Serializer;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement
{
    public sealed class SaveLoadService
    {
        private readonly IDataRepository _repository;
        private readonly ISaveSerializer _serializer;
        private readonly ISaveKeyProvider _keys;

        public SaveLoadService(IDataRepository repository, ISaveSerializer serializer, ISaveKeyProvider keys)
        {
            _repository = repository;
            _serializer = serializer;
            _keys = keys;
        }

        public async UniTask<(bool IsLoaded, TData Data)> TryLoadAsync<TData>(CancellationToken cancellationToken)
            where TData : ISaveData
        {
            string key = _keys.KeyFor<TData>();
            string content = await _repository.ReadAsync(key, cancellationToken);

            if (content != null)
            {
                try
                {
                    return (true, _serializer.Deserialize<TData>(content));
                }
                catch (FormatException exception)
                {
                    Debug.LogWarning($"Сохранение '{key}' повреждено. {exception.Message}");
                }
            }

            string backup = await _repository.ReadBackupAsync(key, cancellationToken);
            if (backup == null)
            {
                if (content != null)
                    throw new FormatException($"Нет резервной копии сохранения '{key}'.");

                return (false, default);
            }

            TData data = _serializer.Deserialize<TData>(backup);
            _repository.RestoreBackup(key);
            Debug.LogWarning($"Сохранение '{key}' восстановлено из резервной копии.");
            return (true, data);
        }

        public UniTask SaveAsync<TData>(TData data) where TData : ISaveData
        {
            string content = _serializer.Serialize(data);

            return _repository.WriteAsync(_keys.KeyFor<TData>(), content);
        }
    }
}
