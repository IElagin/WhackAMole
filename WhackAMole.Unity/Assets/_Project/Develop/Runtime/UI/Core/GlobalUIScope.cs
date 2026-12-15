using _Project.Develop.Runtime.UI.Loading;

namespace _Project.Develop.Runtime.UI.Core
{
    public sealed class GlobalUIScope : ViewScopeService<LoadingScreenCoordinator>
    {
        public GlobalUIScope(LoadingScreenCoordinator loading) : base(new[] { loading }) { }
    }
}
