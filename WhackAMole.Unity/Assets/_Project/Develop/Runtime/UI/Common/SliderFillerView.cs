using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Common
{
    public sealed class SliderFillerView : FillerView
    {
        [SerializeField] private Slider _slider;

        protected override void SetInstantInternal(float value01) => _slider.value = value01;
    }
}
