namespace _Project.Develop.Runtime.Gameplay.Run
{
    public readonly struct RunResult
    {
        public readonly bool Won;
        public readonly int Reward;

        public RunResult(bool won, int reward)
        {
            Won = won;
            Reward = reward;
        }
    }
}
