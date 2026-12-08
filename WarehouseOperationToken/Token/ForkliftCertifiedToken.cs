using WarehouseOperationToken.Interface;

namespace WarehouseOperationToken.Token
{
    /// <summary>
    /// フォークリフト運転資格 ＆ 安全点検完了済みトークン。IWorkerTokenからの昇格で発行。
    /// </summary>
    public sealed class ForkliftCertifiedToken :
    IForkliftCertifiedToken<ForkliftCertifiedToken>
    {
        public string StaffId { get; }
        public string StaffName { get; }
        public DateTime AuthenticatedAt { get; }
        public string LicenseNumber { get; }
        public DateTime SafetyCheckCompletedAt { get; }

        internal ForkliftCertifiedToken(IWorkerToken baseToken, string licenseNumber, DateTime safetyCheckCompletedAt)
        {
            StaffId = baseToken.StaffId;
            StaffName = baseToken.StaffName;
            AuthenticatedAt = baseToken.AuthenticatedAt;
            LicenseNumber = licenseNumber;
            SafetyCheckCompletedAt = safetyCheckCompletedAt;
        }
    }
}