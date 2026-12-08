using System.Windows;
using WarehouseOperationToken.Factory;
using WarehouseOperationToken.Factory.Base;
using WarehouseOperationToken.implements;
using WarehouseOperationToken.implements.Cordinator;
using WarehouseOperationToken.Service;
using WarehouseOperationToken.Token;
using WarehouseOperationToken.ViewModels;



namespace WarehouseOperationToken
{


    ///'App' の partial 宣言では、異なる基底クラスを指定してはいけません
    ///このエラー（CS0263）は、App の partial クラスで基底クラスが食い違っているときに出ます。WPF では App.xaml と App.xaml.cs が同じ App クラスの partial 宣言になるため、両方で同じ基底クラスを指定しなければなりません。
    ///App.xamlの修正
    /// 
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override void OnInitialized()
        {
            base.OnInitialized();

            Container.Resolve<IRegionManager>()
                .RequestNavigate(
                    "MainRegion",
                    nameof(InitialView));
        }


        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(
     IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<
                CertifiedTokenFactory<ForkliftCertifiedToken>,
                ForkliftCertifiedTokenFactory>();

            containerRegistry.RegisterSingleton<AuthenticationService>();

            ViewModelLocationProvider.Register<
    MainWindow,
    MainWindowViewModel>();

            containerRegistry.RegisterForNavigation<InitialView>(
    nameof(InitialView));

            containerRegistry.Register<PrismValidationNavigator>();
            containerRegistry.Register<ForkliftWorkFlowCoordinator>();

            containerRegistry.Register<MainWindowViewModel>();

            containerRegistry.RegisterForNavigation<
                ForkliftWorkView,
                ForkliftWorkViewModel>(
                nameof(ForkliftWorkViewModel));
        }
        ///- AuthenticationServiceをSingleton登録。
        ///- 重複していたNavigation登録を1つに整理。
        ///- 現在のNavigatorが`TargetView`を受け取る設計なので、名前付き登録を残す。
        ///

    }



}
