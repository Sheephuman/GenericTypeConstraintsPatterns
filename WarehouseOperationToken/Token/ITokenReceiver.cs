using WarehouseOperationToken.Interface;

namespace WarehouseOperationToken.Token
{
    // 1. 遷移先の受け入れ契約
    public interface ITokenReceiver<TToken>
        where TToken : IForkliftCertifiedToken<TToken>
    {
        void Receive(TToken token);
    }
}
