using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseOperationToken.Interface
{


    /// <summary>
    /// エリアマネージャー（上長）による特別作業・出荷の承認済み証明を表すインターフェース。
    /// 高額商品の返品処理や危険物の搬出など、通常の作業員権限を超えるコマンド実行時に
    /// where T : ISupervisorApprovalToken の制約として要求します。
    public interface ISupervisorApprovalToken
    {

        /// <summary>承認者のID</summary>
        string ApproverId { get; }

        /// <summary>特別作業の承認理由（例：「危険物エリア第3レーン搬出許可」）</summary>
        string ApprovalReason { get; }

        /// <summary>承認日時</summary>
        DateTime ApprovedAt { get; }
    }
}

