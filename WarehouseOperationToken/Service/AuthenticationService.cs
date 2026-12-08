using WarehouseOperationToken.Interface;
using WarehouseOperationToken.Token;

namespace WarehouseOperationToken.Service
{


    /// <summary>
    /// 処理の境界は次のとおり。
//1. RegisterWorker：作業者ID・パスワード・氏名を登録する。
//2. AuthenticateAsync：登録済み情報と照合し、成功時だけ WorkerToken を返す。
//デモ用なので、パスワードはメモリ上に平文で保持する。アプリ終了時に登録情報は消える。実運用向けの認証方式ではない。
    /// </summary>
    public sealed class AuthenticationService
    {
        private readonly object _sync = new();

        // 登録済みWorkerをメモリ上で保持       
        private readonly Dictionary<string, (string Password, string StaffName)>
            _workers = new(StringComparer.Ordinal);

        public (bool IsSuccess, string Message) RegisterWorker(
            string staffId,
            string password,
            string staffName)
        {
            if (string.IsNullOrWhiteSpace(staffId))
                return (false, "作業者IDを入力してください。");

            if (string.IsNullOrWhiteSpace(password))
                return (false, "パスワードを入力してください。");

            if (string.IsNullOrWhiteSpace(staffName))
                return (false, "作業者名を入力してください。");

            staffId = staffId.Trim();
            staffName = staffName.Trim();

            lock (_sync)
            {
                if (_workers.ContainsKey(staffId))
                    return (false, "この作業者IDは既に登録されています。");

                _workers.Add(staffId, (password, staffName));
            }

            return (true, "Workerを登録しました。");
        }

        public Task<IWorkerToken?> AuthenticateAsync(
            string staffId,
            string password)
        {
            if (string.IsNullOrWhiteSpace(staffId) ||
                string.IsNullOrWhiteSpace(password))
            {
                return Task.FromResult<IWorkerToken?>(null);
            }

            (string Password, string StaffName) worker;

            lock (_sync)
            {
                if (!_workers.TryGetValue(staffId.Trim(), out worker))
                    return Task.FromResult<IWorkerToken?>(null);
            }

            if (!string.Equals(
                    password, worker.Password, StringComparison.Ordinal))
            {
                return Task.FromResult<IWorkerToken?>(null);
            }

            IWorkerToken token = new WorkerToken(
                staffId.Trim(),
                worker.StaffName,
                DateTime.UtcNow);

            return Task.FromResult<IWorkerToken?>(token);
        }
    }
}