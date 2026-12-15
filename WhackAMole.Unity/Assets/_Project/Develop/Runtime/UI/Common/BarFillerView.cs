using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Common
{
    public sealed class BarFillerView : FillerView
    {
        [SerializeField] private Image _image;

        protected override void SetInstantInternal(float value01)
        {
            if (_image.type == Image.Type.Filled)
                _image.fillAmount = value01;
            else
                _image.rectTransform.anchorMax = new Vector2(value01, 1f);
        }
    }
}
