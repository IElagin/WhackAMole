using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Common;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Gameplay
{
    public sealed class HudView : ViewBase
    {
        [SerializeField] private Text _level;
        [SerializeField] private CountView _hitsCount;
        [SerializeField] private Text _lives;
        [SerializeField] private Text _keys;

        public override void Show() { }

        public void Initialize(int level, int holes, int required)
        {
            _level.text = $"Уровень {level}";
            _keys.text = $"Лунки   1–{holes}     ·     Слева направо, сверху вниз";
            _hitsCount.SetGoal(required);
        }

        public void SetLives(int lives) => _lives.text = lives.ToString();

        public void SetHits(int hits) => _hitsCount.SetValueAnimated(hits);

        public void BeginRun() => base.Show();
    }
}
