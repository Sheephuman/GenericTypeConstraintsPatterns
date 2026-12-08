using WarehouseOperationToken.Interface;

namespace WarehouseOperationToken.Token
{
    // 1. 遷移先の受け入れ契約
    public interface ITokenReceiver<TViewModel>
        where TViewModel : IForkliftCertifiedToken<TViewModel>
    {
        void Receive(IForkliftCertifiedToken<TViewModel> token);
    }
}
