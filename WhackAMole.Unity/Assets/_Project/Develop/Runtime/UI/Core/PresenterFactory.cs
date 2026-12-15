using VContainer;

namespace _Project.Develop.Runtime.UI.Core
{
    public sealed class PresenterFactory : IPresenterFactory
    {
        private readonly IObjectResolver _resolver;

        public PresenterFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public TPresenter Create<TPresenter>(IView view, IPresenterParams presenterParams = null)
            where TPresenter : Presenter
        {
            TPresenter presenter = _resolver.Resolve<TPresenter>();
            presenter.Setup(view, presenterParams);

            return presenter;
        }
    }
}
