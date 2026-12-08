using WarehouseOperationToken.Factory.Base;
using WarehouseOperationToken.Interface;
using WarehouseOperationToken.Token;

namespace WarehouseOperationToken.Factory
{
    internal sealed class ForkliftCertifiedTokenFactory : CertifiedTokenFactory<ForkliftCertifiedToken>
    {


        public override ForkliftCertifiedToken Create(IWorkerToken baseToken, string licenseNumber, DateTime safetyCheckCompletedAt)
        {
            ArgumentNullException.ThrowIfNull(baseToken);


            if (string.IsNullOrWhiteSpace(licenseNumber))
                throw new ArgumentException(
                    "資格番号が必要です。",
                    nameof(licenseNumber));

            if (safetyCheckCompletedAt == default)
                throw new ArgumentException(
                    "安全点検完了日時が不正です。",
                    nameof(safetyCheckCompletedAt));



            return new ForkliftCertifiedToken(baseToken, licenseNumber, safetyCheckCompletedAt);
        }


    }
}

