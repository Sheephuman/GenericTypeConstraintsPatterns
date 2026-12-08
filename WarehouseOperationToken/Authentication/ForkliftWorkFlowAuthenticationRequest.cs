using WarehouseOperationToken.Interface;
using WarehouseOperationToken.Token;

namespace WarehouseOperationToken.Authentication
{
    internal class ForkliftWorkFlowAuthenticationRequest<TSafetyCheck>
        where TSafetyCheck : IValidatable
    {
        public required string RegionName { get; init; }
        public required string TargetView { get; init; }
        public required string StaffId { get; init; }
        public required string Password { get; init; }
        public required string LicenseNumber { get; init; }

        public required ValidationToken<TSafetyCheck>
            SafetyCheckToken
        { get; init; }
    }
}