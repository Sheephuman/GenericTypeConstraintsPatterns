using WarehouseOperationToken.Interface;

namespace WarehouseOperationToken.implements
{
    public sealed class ForkliftWorkInputValidator : IValidatable
    {
        public string LicenseNumber { get; }

        public string SafetyCheckCompletedAtText { get; }

        public DateTime? SafetyCheckCompletedAt { get; private set; }

        public ForkliftWorkInputValidator(
            string licenseNumber,
            string safetyCheckCompletedAtText)
        {
            LicenseNumber = licenseNumber;
            SafetyCheckCompletedAtText = safetyCheckCompletedAtText;
        }

        public ValidationResult Validate()
        {
            SafetyCheckCompletedAt = null;

            if (string.IsNullOrWhiteSpace(LicenseNumber))
                return ValidationResult.Failure("資格番号が未入力です。");

            if (!DateTime.TryParse(
                SafetyCheckCompletedAtText,
                out DateTime parsedDate))
                return ValidationResult.Failure("点検日時の形式が不正です。");

            if (parsedDate > DateTime.Now)
                return ValidationResult.Failure("点検日時に未来の日時は指定できません。");

            SafetyCheckCompletedAt = parsedDate;

            return ValidationResult.Success();
        }
    }
}