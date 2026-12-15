using _Project.Develop.Runtime.UI.Core;

namespace _Project.Develop.Runtime.UI.Popups
{
    public sealed class PopupPresenterParams : IPresenterParams
    {
        public readonly Presenter ContentPresenter;
        public readonly ContentShowTiming ContentShowTiming;

        public PopupPresenterParams(Presenter contentPresenter,
            ContentShowTiming contentShowTiming = ContentShowTiming.WithOpen)
        {
            ContentPresenter = contentPresenter;
            ContentShowTiming = contentShowTiming;
        }
    }
}
