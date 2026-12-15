using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Project.Develop.Runtime.UI.Core
{
    public sealed class ViewFactory
    {
        public async UniTask<T> CreateAsync<T>(string path, Transform layer, CancellationToken token)
            where T : Component
        {
            var prefab = await Resources.LoadAsync<GameObject>(path).ToUniTask(cancellationToken: token);
            token.ThrowIfCancellationRequested();

            if (prefab is not GameObject asset || !asset.TryGetComponent(out T view))
                throw new InvalidOperationException($"Missing {typeof(T).Name} on '{path}'.");

            return Object.Instantiate(view, layer, false);
        }

        public void Release(Component view)
        {
            if (view == null)
                return;

            view.gameObject.SetActive(false);
            Object.Destroy(view.gameObject);
        }
    }
}
