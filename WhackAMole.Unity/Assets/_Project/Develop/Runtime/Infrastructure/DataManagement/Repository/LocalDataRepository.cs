using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Repository
{
    public sealed class LocalDataRepository : IDataRepository
    {
        private const string FOLDER_NAME = "Saves";
        private const string SAVE_FILE_EXTENSION = "json";
        private const string TEMP_FILE_EXTENSION = "tmp";
        private const string BACKUP_FILE_EXTENSION = "bak";
        private const string CORRUPTED_FILE_EXTENSION = "corrupted";

        public static string FolderPath => Path.Combine(Application.persistentDataPath, FOLDER_NAME);

        public UniTask<string> ReadAsync(string key, CancellationToken cancellationToken) =>
            ReadFileAsync(FullPathFor(key), cancellationToken);

        public UniTask<string> ReadBackupAsync(string key, CancellationToken cancellationToken) =>
            ReadFileAsync(WithExtension(FullPathFor(key), BACKUP_FILE_EXTENSION), cancellationToken);

        private static UniTask<string> ReadFileAsync(string path, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (File.Exists(path) == false)
                return UniTask.FromResult<string>(null);

            return UniTask.FromResult(File.ReadAllText(path));
        }

        public UniTask WriteAsync(string key, string content)
        {
            Directory.CreateDirectory(FolderPath);

            string path = FullPathFor(key);
            string tempPath = WithExtension(path, TEMP_FILE_EXTENSION);

            File.WriteAllText(tempPath, content);

            if (File.Exists(path))
                File.Replace(tempPath, path, WithExtension(path, BACKUP_FILE_EXTENSION));
            else
                File.Move(tempPath, path);

            return UniTask.CompletedTask;
        }

        public void RestoreBackup(string key)
        {
            string path = FullPathFor(key);
            string tempPath = WithExtension(path, TEMP_FILE_EXTENSION);
            File.Copy(WithExtension(path, BACKUP_FILE_EXTENSION), tempPath, true);

            if (File.Exists(path))
                File.Replace(tempPath, path, WithExtension(path, CORRUPTED_FILE_EXTENSION));
            else
                File.Move(tempPath, path);
        }

        private static string FullPathFor(string key) =>
            WithExtension(Path.Combine(FolderPath, key), SAVE_FILE_EXTENSION);

        private static string WithExtension(string path, string extension) => path + "." + extension;
    }
}
