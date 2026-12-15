using UnityEngine;

namespace _Project.Develop.Runtime.UI.Core
{
    public abstract class ViewBase : MonoBehaviour, IView
    {
        public virtual void Show() => gameObject.SetActive(true);
        public virtual void Hide() => gameObject.SetActive(false);
    }
}
