    using WarehouseOperationToken.Interface;

    namespace WarehouseOperationToken.Factory.Base
    {

        //Token生成処理の共通契約を定義
        public abstract class CertifiedTokenFactory<TToken>
        {
            public abstract TToken Create(
         IWorkerToken baseToken,
         string licenseNumber,
         DateTime safetyCheckCompletedAt);
        }

    }
