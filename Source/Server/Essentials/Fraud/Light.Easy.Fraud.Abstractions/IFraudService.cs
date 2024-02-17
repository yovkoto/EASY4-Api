namespace Light.Easy.Fraud.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Fraud.Domain.Model;
    using System.Threading.Tasks;

    public interface IFraudService
    {
        Task<BaseWrapperResponse> CreateAsync(OperationContextTyped<PasswordMaskCreate> context);

        Task<BaseWrapperResponse> RemoveAsync(OperationContextTyped<PasswordMaskCreate> context);

        Task<BaseWrapperResponse> ValidateAsync(OperationContextTyped<PasswordMaskValidate> context);

        Task<BaseWrapperResponse> CanLoginAsync(OperationContextTyped<PasswordMaskValidate> context);

        Task<BaseWrapperResponse> BlockMsisdnAsync(OperationContextTyped<MsisdnModel> context);

        Task<BaseWrapperResponse> CanLoginMsisdnAsync(OperationContextTyped<MsisdnModel> context);
    }
}
