using Prism.Mvvm;
using WarehouseOperationToken.implements;
using WarehouseOperationToken.Token;

namespace WarehouseOperationToken.ViewModels
{

    //PrimaryConstracter
    public class ForkliftWorkViewModel(PrismValidationNavigator navigator) :
        BindableBase,
        ITokenReceiver<ForkliftCertifiedToken>,
        INavigationAware
    {
        private ForkliftCertifiedToken? _token;

        public ForkliftCertifiedToken? Token
        {
            get => _token;
            private set => SetProperty(ref _token, value);
        }

        // Token受け取り
        public void Receive(ForkliftCertifiedToken token)
        {
            ArgumentNullException.ThrowIfNull(token);
            Token = token;
        }

        // 画面遷移時
        public void OnNavigatedTo(NavigationContext context)
        {
            if (!context.Parameters.ContainsKey("ForkliftToken"))
            {
                throw new InvalidOperationException(
                    "資格認証Tokenが渡されていません。");
            }

            var token = context.Parameters
                .GetValue<ForkliftCertifiedToken>("ForkliftToken");

            Receive(token);
        }

        

        public void Receive(Interface.IForkliftCertifiedToken<ForkliftCertifiedToken> token)
        {
            throw new NotImplementedException();
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            throw new NotImplementedException();
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            throw new NotImplementedException();
        }

        private readonly PrismValidationNavigator _navigator = navigator
                ?? throw new ArgumentNullException(nameof(navigator));
    }
}