using Asap3.UI.Services;
using Asap3.UI.Views;
using Prism.Ioc;
using Prism.Unity;           // 关键：使用 Unity 版本的 PrismApplication
using System.ComponentModel;
using System.Windows;
using Asap3.UI;
using Asap3.Core.Domain;
using Asap3.Core.Infrastructure.TcpIp;

namespace Asap3.UI
{
    public partial class App : PrismApplication
    {
        protected override Window CreateShell() => Container.Resolve<MainWindow>();

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<IAsap3Protocol, TcpIpProtocol>();
            containerRegistry.RegisterSingleton<IProtocolFactory, ProtocolFactory>();
        }
    }
}
