using Prism.Mvvm;
using WarehouseOperationToken.implements;
using WarehouseOperationToken.Interface;
using WarehouseOperationToken.Token;

namespace WarehouseOperationToken.ViewModels
{
    /// <summary>
    /// フォークリフト作業画面。
    /// ITokenReceiver&lt;T&gt; の型制約により、
    /// 資格確認済みToken以外を受け取れないことをコンパイル時に保証する。
    /// </summary>
    public class ForkliftWorkViewModel :
        BindableBase,
        ITokenReceiver<ForkliftCertifiedToken>,   // ← ここが制約の入口
        INavigationAware
    {
        private readonly PrismValidationNavigator _navigator;

        private ForkliftCertifiedToken? _token;
        public ForkliftCertifiedToken? Token
        {
            get => _token;
            private set => SetProperty(ref _token, value);
        }

        public ForkliftWorkViewModel(PrismValidationNavigator navigator)
        {
            _navigator = navigator
                ?? throw new ArgumentNullException(nameof(navigator));
        }

     

        public void OnNavigatedTo(NavigationContext context)
        {
            // NavigationParameter からも型で受け取る
            // ここで型が違うと実行時例外になるが、
            // 呼び出し元が ITokenReceiver<ForkliftCertifiedToken> を
            // 満たすTokenしか渡せない設計にしておく
            if (!context.Parameters.TryGetValue(
                    "ForkliftToken", out ForkliftCertifiedToken? token)
                || token is null)
            {
                throw new InvalidOperationException(
                    "資格認証済みTokenが渡されていません。");
            }

            Receive(token);
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
            => true;

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            // 必要ならTokenクリアなど
        }

      

        public void Receive(ForkliftCertifiedToken token)
        {
            ArgumentNullException.ThrowIfNull(token);

            // インターフェース経由で受け取ったTokenを具象型に変換して保持
            if (token is ForkliftCertifiedToken concreteToken)
            {
                Token = concreteToken;
                return;
            }

            // 想定外の実装が渡された場合
            throw new ArgumentException(
                $"ForkliftCertifiedToken 以外の型は受け取れません。実際の型: {token.GetType().Name}",
                nameof(token));
        }

    }

}