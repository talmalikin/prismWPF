using Prism.Ioc;
using Prism.Modularity;
using prismWPF.Interfaces;
using prismWPF.Services;
using prismWPF.Views;
using System.Windows;

namespace prismWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.Register<IImageProcessor, ImageProcessorService>();
            containerRegistry.Register<IImageLoader, ImageLoaderService>();

        }
        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            base.ConfigureModuleCatalog(moduleCatalog);
            moduleCatalog.AddModule<mainModules>();
        }
    }
}
