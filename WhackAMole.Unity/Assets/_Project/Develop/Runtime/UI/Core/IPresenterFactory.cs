namespace _Project.Develop.Runtime.UI.Core
{
    public interface IPresenterFactory
    {
        TPresenter Create<TPresenter>(IView view, IPresenterParams presenterParams = null)
            where TPresenter : Presenter;
    }
}
