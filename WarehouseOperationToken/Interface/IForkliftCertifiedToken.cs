namespace WarehouseOperationToken.Interface
{

    //フォークリフト運転資格の証明インターフェース

    /// <summary>
    /// 自己型制約
    /// </summary>
    /// <typeparam name="TToken"></typeparam>
    public interface IForkliftCertifiedToken<TToken> : IWorkerToken
        where TToken : IForkliftCertifiedToken<TToken>
    {
        string LicenseNumber { get; }
        DateTime SafetyCheckCompletedAt { get; }
    }

}
