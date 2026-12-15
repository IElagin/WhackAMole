using _Project.Develop.Runtime.UI.Core;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Common
{
    public abstract class FillerView : ViewBase
    {
        public void SetInstant(float value01) => SetInstantInternal(Mathf.Clamp01(value01));

        protected abstract void SetInstantInternal(float value01);
    }
}
