using WarehouseOperationToken.implements;
using WarehouseOperationToken.Interface;

namespace WarehouseOperationToken.Validation
{

    /// <summary>
    /// 1. ForkliftSafetyCheck が安全点検の完了記録を表す。
    /// 2. IValidatable によって検証処理を要求する。
    ///3. ValidationToken<ForkliftSafetyCheck>.Create() が検証成功時だけTokenを生成する。
    /////4. RequestはそのTokenを要求する。
    ///
    /// 型制約は不正な型の組み合わせを排除しますが、点検記録の真正性までは保証しません。
    /// 対応：点検記録の真正性を検証した型を作る。　→今回は複雑化しすぎるため避ける
    /// </summary>
    public sealed class ForkliftSafetyCheck : IValidatable
    {
        public DateTime CompletedAt { get; }

        public ForkliftSafetyCheck(DateTime completedAt)
        {
            CompletedAt = completedAt;
        }

        public ValidationResult Validate()
        {
            if (CompletedAt == default)
            {
                return ValidationResult.Failure(
                    "安全点検の完了日時が不正です。");
            }

            return ValidationResult.Success();
        }
    }
}