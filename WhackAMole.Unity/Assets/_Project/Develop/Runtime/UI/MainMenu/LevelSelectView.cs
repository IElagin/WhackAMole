using _Project.Develop.Runtime.UI.Core;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.MainMenu
{
    public class LevelSelectView : ViewBase
    {
        [SerializeField] private Transform _levelsContainer;

        public Transform LevelsContainer => _levelsContainer;
    }
}
