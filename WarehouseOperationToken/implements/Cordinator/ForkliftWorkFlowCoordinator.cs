using System;
using System.Threading.Tasks;
using WarehouseOperationToken.Authentication;
using WarehouseOperationToken.Factory.Base;
using WarehouseOperationToken.Interface;
using WarehouseOperationToken.Service;
using WarehouseOperationToken.Token;
using WarehouseOperationToken.Validation;
using WarehouseOperationToken.implements;

namespace WarehouseOperationToken.implements.Cordinator
{
    public sealed class ForkliftWorkFlowCoordinator
    {
        private readonly AuthenticationService _authenticationService;
        private readonly PrismValidationNavigator _navigator;
        private readonly CertifiedTokenFactory<ForkliftCertifiedToken> _tokenFactory;

        public ForkliftWorkFlowCoordinator(
            PrismValidationNavigator navigator,
            CertifiedTokenFactory<ForkliftCertifiedToken> tokenFactory,
            AuthenticationService authenticationService)
        {
            _navigator = navigator
                ?? throw new ArgumentNullException(nameof(navigator));

            _tokenFactory = tokenFactory
                ?? throw new ArgumentNullException(nameof(tokenFactory));

            _authenticationService = authenticationService
                ?? throw new ArgumentNullException(nameof(authenticationService));
        }

        internal async Task<(bool IsSuccess, string Message)>
            ExecuteAsync<TViewModel>(
                ForkliftWorkFlowAuthenticationRequest<ForkliftSafetyCheck>
                    forkliftAuthenticationRequest)
            where TViewModel : class,
                ITokenReceiver<ForkliftCertifiedToken>
        {
            ArgumentNullException.ThrowIfNull(forkliftAuthenticationRequest);

            if (string.IsNullOrWhiteSpace(
                    forkliftAuthenticationRequest.LicenseNumber))
            {
                return (false, "資格番号がありません。");
            }

            if (forkliftAuthenticationRequest.SafetyCheckToken is null)
            {
                return (false, "安全点検が完了していません。");
            }

            IWorkerToken? workerToken =
                await _authenticationService.AuthenticateAsync(
                    forkliftAuthenticationRequest.StaffId,
                    forkliftAuthenticationRequest.Password);

            if (workerToken is null)
            {
                return (false, "本人認証に失敗しました。");
            }

            ForkliftCertifiedToken forkliftToken =
                _tokenFactory.Create(
                    workerToken,
                    forkliftAuthenticationRequest.LicenseNumber,
                    forkliftAuthenticationRequest
                        .SafetyCheckToken.Value.CompletedAt);
            
            
            _navigator.Navigate<TViewModel>(
                forkliftAuthenticationRequest.RegionName,
                forkliftToken);

            return (true, "作業画面への遷移を要求しました。");
        }
    }
}