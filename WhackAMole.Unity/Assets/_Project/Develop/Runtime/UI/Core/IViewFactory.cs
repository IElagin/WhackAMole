using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Core
{
    public interface IViewFactory
    {
        UniTask<TView> CreateAsync<TView>(string address, Transform parent, bool pool = false,
            CancellationToken cancellationToken = default)
            where TView : class, IView;

        void Release(IView view);
    }
}
