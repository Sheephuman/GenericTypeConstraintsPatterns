using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseOperationToken.Interface
{
    /// <summary>
    ///     某物流会社スタッフのTokenを保持
    /// </summary>
    public interface IWorkerToken
    {   
        string StaffId { get; }
        string StaffName { get; }
        DateTime AuthenticatedAt { get; }
    }

}
