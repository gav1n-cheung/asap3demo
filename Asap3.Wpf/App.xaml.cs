using Asap3.UI.Services;
using Asap3.UI.Views;
using Prism.Ioc;
using Prism.Unity;         
using System.ComponentModel;
using System.Windows;
using Asap3.UI;
using Asap3.Core.Domain;
using Asap3.Core.Infrastructure.TcpIp;
using Asap3.Application;

namespace Asap3.UI
{
    public partial class App : PrismApplication
    {
        protected override Window CreateShell() => Container.Resolve<MainWindow>();

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
           containerRegistry.RegisterSingleton<IAsap3ModuleFactory, TcpIpModuleFactory>();
            containerRegistry.Register<Asap3ClientUseCase>();
        }
    }
}
