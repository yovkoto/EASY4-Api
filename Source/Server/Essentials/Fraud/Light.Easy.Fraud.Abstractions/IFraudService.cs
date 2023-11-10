namespace Light.Easy.Fraud.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Fraud.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IFraudService
    {
        Task<BaseWrapperResponse> ValidateAsync(OperationContextTyped<PasswordMaskCreate> context);
    }
}
