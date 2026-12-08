namespace WarehouseOperationToken.Interface
{

    //フォークリフト運転資格の証明インターフェース
    public interface IForkliftCertifiedToken<TToken> : IWorkerToken
    {
        string LicenseNumber { get; }
        DateTime SafetyCheckCompletedAt { get; }
    }

}
