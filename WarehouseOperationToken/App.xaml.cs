using System.Windows;
using Prism.Ioc;

using WarehouseOperationToken.Factory;
using WarehouseOperationToken.Factory.Base;
using WarehouseOperationToken.Interface;          // IForkliftCertifiedToken 用
using WarehouseOperationToken.Token;             // ForkliftCertifiedToken 用
using WarehouseOperationToken.implements;
using WarehouseOperationToken.implements.Cordinator;
using WarehouseOperationToken.Service;
using WarehouseOperationToken.ViewModels;

namespace WarehouseOperationToken
{
    public partial class App : PrismApplication
    {
        protected override void OnInitialized()
        {
            base.OnInitialized();

            Container.Resolve<IRegionManager>()
                .RequestNavigate("MainRegion", nameof(InitialView));
        }

        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

            protected override void RegisterTypes(IContainerRegistry containerRegistry)
            {
                // 自己型制約版 ForkliftCertifiedToken を生成する Factory
                containerRegistry.RegisterSingleton<
                    CertifiedTokenFactory<ForkliftCertifiedToken>,
                    ForkliftCertifiedTokenFactory>();

            containerRegistry.RegisterSingleton<AuthenticationService>();

            containerRegistry.Register<PrismValidationNavigator>();
            containerRegistry.Register<ForkliftWorkFlowCoordinator>();

            // View / ViewModel
            ViewModelLocationProvider.Register<MainWindow, MainWindowViewModel>();

            containerRegistry.RegisterForNavigation<InitialView>(nameof(InitialView));

            containerRegistry.RegisterForNavigation<
                ForkliftWorkView,
                ForkliftWorkViewModel>(nameof(ForkliftWorkView));

            containerRegistry.Register<MainWindowViewModel>();
        }
    }
}