using WarehouseOperationToken.Interface;



namespace WarehouseOperationToken.Token
    {
        /// <summary>
        /// 本人認証済みの職員情報を保持するToken
        /// </summary>
        public sealed class WorkerToken : IWorkerToken
        {
            public string StaffId { get; }
            public string StaffName { get; }
            public DateTime AuthenticatedAt { get; }

            /// <summary>
            /// AuthenticationServiceからの生成を想定
            /// </summary>
            internal WorkerToken(
                string staffId,
                string staffName,
                DateTime authenticatedAt)
            {
                if (string.IsNullOrWhiteSpace(staffId))
                    throw new ArgumentException(
                        "職員IDが必要です。", nameof(staffId));

                if (string.IsNullOrWhiteSpace(staffName))
                    throw new ArgumentException(
                        "職員名が必要です。", nameof(staffName));

                if (authenticatedAt == default)
                    throw new ArgumentException(
                        "認証日時が不正です。", nameof(authenticatedAt));

                StaffId = staffId;
                StaffName = staffName;
                AuthenticatedAt = authenticatedAt;
            }
        }
    }

