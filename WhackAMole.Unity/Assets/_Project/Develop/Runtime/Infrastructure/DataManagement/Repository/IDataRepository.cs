using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Repository
{
    public interface IDataRepository
    {
        UniTask<string> ReadAsync(string key, CancellationToken cancellationToken);
        UniTask WriteAsync(string key, string content);
        UniTask<string> ReadBackupAsync(string key, CancellationToken cancellationToken);
        void RestoreBackup(string key);
    }
}
