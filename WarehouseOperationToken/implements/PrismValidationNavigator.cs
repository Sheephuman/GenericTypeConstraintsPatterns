

using WarehouseOperationToken.Token;

namespace WarehouseOperationToken.implements
{
    public class PrismValidationNavigator
    {
        /// <summary>
        /// IRegionManager:nugetのWPF.Prismを使用
        /// </summary>
        private readonly IRegionManager _regionManager;

        public PrismValidationNavigator(IRegionManager regionManager)
        {
            _regionManager = regionManager
                ?? throw new ArgumentNullException(nameof(regionManager));
        }


        /// <summary>
        ///    where TViewModel : class, ITokenReceiver<ForkliftCertifiedToken>の意味
        /// TViewModel は参照型であること。      
        ///  TViewModel は ITokenReceiver < ForkliftCertifiedToken > を実装していること。
        ///  そのインターフェースは ForkliftCertifiedToken を受け取れること。
        /// </summary>
        /// <typeparam name="TViewModel"></typeparam>
        /// <param name="regionName"></param>
        /// <param name="targetView"></param>
        /// <param name="token"></param>
        // 変更前 public void Navigate<TViewModel>(
        //    string regionName,
        //    string targetView,
        ///ForkliftCertifiedToken token)
        ///
        public void Navigate<TViewModel>(
     string regionName,
     ForkliftCertifiedToken token)
        where TViewModel :
           class, ITokenReceiver<ForkliftCertifiedToken>
        {
            ArgumentNullException.ThrowIfNull(token);

            var parameters = new NavigationParameters
        {
            { "ForkliftToken", token }
        };

            _regionManager.RequestNavigate(
                regionName,
                typeof(TViewModel).Name,　　/// TViewModelから直接取得する
                parameters);
        }



    }
}
