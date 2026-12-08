using System.Diagnostics.CodeAnalysis;

namespace WarehouseOperationToken
{

    /// <summary>
    /// トークン発行結果を表すジェネリッククラス。
    /// bool値とToken（null許容）の不整合をコンストラクタ隠蔽によって防ぎます。
    /// </summary>
    public sealed class TokenIssueResult<TToken> where TToken : class
    {
        /// <summary>
        /// true の場合、Token が null でないことをコンパイラに保証する
        /// </summary>
        [MemberNotNullWhen(true, nameof(Token))]
        public bool IsSuccess { get; }

        public string Message { get; }
        public TToken? Token { get; }

        // 外部からの矛盾した生成（true なのに null 等）を禁止
        private TokenIssueResult(bool isSuccess, string message, TToken? token)
        {
            IsSuccess = isSuccess;
            Message = message;
            Token = token;
        }

        // 成功時は必ず非nullの Token を要求する
        public  TokenIssueResult<TToken> Success(TToken token, string message = "資格認証に成功しました。")
            => new(true, message, token);

        // 失敗時は自動的に Token を null に固定する
        public TokenIssueResult<TToken> Failure(string message)
            => new(false, message, null);
    }
}
