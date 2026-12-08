using System;
using System.Threading.Tasks;
using Prism.Commands;
using Prism.Mvvm;
using WarehouseOperationToken.Authentication;
using WarehouseOperationToken.implements.Cordinator;
using WarehouseOperationToken.Service;
using WarehouseOperationToken.Token;
using WarehouseOperationToken.Validation;

namespace WarehouseOperationToken.ViewModels
{
    internal class MainWindowViewModel : BindableBase
    {
        private readonly ForkliftWorkFlowCoordinator _coordinator;
        private readonly AuthenticationService _authenticationService;

        public MainWindowViewModel(
            ForkliftWorkFlowCoordinator coordinator,
            AuthenticationService authenticationService)
        {
            _coordinator = coordinator
                ?? throw new ArgumentNullException(nameof(coordinator));

            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));

            RegisterWorkerCommand = new DelegateCommand(
                RegisterWorker, CanRegisterWorker)
                .ObservesProperty(() => StaffId)
                .ObservesProperty(() => StaffName)
                .ObservesProperty(() => Password);

            CompleteSafetyCheckCommand = new DelegateCommand(
                CompleteSafetyCheck);

            StartWorkCommand = new DelegateCommand(
                async () => await StartWorkAsync(), CanStartWork)
                .ObservesProperty(() => StaffId)
                .ObservesProperty(() => Password)
                .ObservesProperty(() => LicenseNumber)
                .ObservesProperty(() => SafetyCheckToken);
        }

        private string _staffId = "";
        public string StaffId
        {
            get => _staffId;
            set => SetProperty(ref _staffId, value);
        }

        private string _staffName = "";
        public string StaffName
        {
            get => _staffName;
            set => SetProperty(ref _staffName, value);
        }

        private string _password = "";
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        private string _licenseNumber = "";
        public string LicenseNumber
        {
            get => _licenseNumber;
            set => SetProperty(ref _licenseNumber, value);
        }

        private ValidationToken<ForkliftSafetyCheck>? _safetyCheckToken;
        public ValidationToken<ForkliftSafetyCheck>? SafetyCheckToken
        {
            get => _safetyCheckToken;
            private set => SetProperty(ref _safetyCheckToken, value);
        }

        private string _message = "";
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public DelegateCommand RegisterWorkerCommand { get; }
        public DelegateCommand CompleteSafetyCheckCommand { get; }
        public DelegateCommand StartWorkCommand { get; }

        private bool CanRegisterWorker()
        {
            return !string.IsNullOrWhiteSpace(StaffId)
                && !string.IsNullOrWhiteSpace(StaffName)
                && !string.IsNullOrWhiteSpace(Password);
        }

        private void RegisterWorker()
        {
            var result = _authenticationService.RegisterWorker(
                StaffId, Password, StaffName);

            Message = result.Message;
        }

        private void CompleteSafetyCheck()
        {
            var result = ValidationToken<ForkliftSafetyCheck>.Create(
                new ForkliftSafetyCheck(DateTime.UtcNow));

            SafetyCheckToken = result.Token;
            Message = result.Result.Message;
        }

        private bool CanStartWork()
        {
            return !string.IsNullOrWhiteSpace(StaffId)
                && !string.IsNullOrWhiteSpace(Password)
                && !string.IsNullOrWhiteSpace(LicenseNumber)
                && SafetyCheckToken is not null;
        }

        private async Task StartWorkAsync()
        {
            var request =
                new ForkliftWorkFlowAuthenticationRequest<ForkliftSafetyCheck>
                {
                    RegionName = "MainRegion",
                    TargetView = nameof(ForkliftWorkViewModel),
                    StaffId = StaffId,
                    Password = Password,
                    LicenseNumber = LicenseNumber,
                    SafetyCheckToken = SafetyCheckToken!
                };

            try
            {
                var result =
                    await _coordinator.ExecuteAsync<ForkliftWorkViewModel>(
                        request);

                Message = result.Message;
            }
            catch (Exception)
            {
                Message = "処理に失敗しました。";
            }
        }
    }
}