using System;
using System.Collections.Generic;
using System.Text;
using WarehouseOperationToken.Interface;

namespace WarehouseOperationToken.implements
{
    internal class ForkliftWorkFlowRequest
    {
        public required string RegionName { get; init; }
        public required string TargetView { get; init; }
        public required IWorkerToken WorkerToken { get; init; }
        public required string LicenseNumber { get; init; }
        public required bool IsSafetyCheckPassed { get; init; }
        public required DateTime SafetyCheckCompletedAt { get; init; }
    }
}
