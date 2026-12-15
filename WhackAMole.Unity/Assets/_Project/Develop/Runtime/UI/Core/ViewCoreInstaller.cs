using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.UI.Core
{
    public static class ViewCoreInstaller
    {
        public static void InstallViewCore(this IContainerBuilder builder, string scopeName)
        {
            builder.RegisterEntryPoint<ViewFactory>().AsSelf().WithParameter(scopeName);
            builder.Register<PresenterFactory>(Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}
