namespace Light.Easy.Fraud.Abstractions
{
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Fraud.Domain.Mongo;
    using Light.Easy.Osf.Domain.ServicePin;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public interface IFraudService
    {
        Task<BaseWrapperResponse> CreateAsync(OperationContextTyped<PasswordMaskCreate> context);

        Task<BaseWrapperResponse> RemoveAsync(OperationContextTyped<PasswordMaskCreate> context);

        Task<BaseWrapperResponse> ValidateAsync(OperationContextTyped<PasswordMaskValidate> context);

        Task<BaseWrapperResponse> CanLoginAsync(OperationContextTyped<PasswordMaskValidate> context);

        Task<BaseWrapperResponse> BlockMsisdnAsync(OperationContextTyped<MsisdnModel> context);

        Task<BaseWrapperResponse> CanLoginMsisdnAsync(OperationContextTyped<MsisdnModel> context);

        Task<BaseWrapperResponse> UpdateFraudInfo(OperationContextTyped<MsisdnModel> context);

        Task<IEnumerable<CustomerPasswordMG>> List();

        Task<BaseWrapperResponse> IsDealerBlocked(OperationContextTyped<FraudEntity> context);

        Task<BaseWrapperResponse> ServicepinInitiate(OperationContextTyped<PasswordMask> ctx);

        Task<BaseWrapperResponse> ServicepinValidate(OperationContextTyped<PasswordMaskValidate> ctx);

        Task<BaseWrapperResponse> ServicepinCheck(OperationContextTyped<PasswordMaskCreate> ctx);

        Task<BaseWrapperResponse> TryBlockMsisdn(OperationContextTyped<TryBlockModel> context);

        Task<BaseWrapperResponse> ResetWrongAttemptsCounter(OperationContextTyped<MsisdnModel> context);
    }
}
