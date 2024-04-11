namespace Light.Easy.Web.Otelo.BusinessLogic.Abstractions
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;

    public interface ILegacyService
    {
        Task<T> RunWithAuthLocal<T>(OperationContext context, Func<OperationContext, AuthToken, T> runnable);

        Task<T> RunWithAuthDirect<T>(OperationContext context, Func<OperationContext, AuthToken, T> runnable);

        ImeiRegister ImeiRegister(OperationContext operation);

        TerminateContractGet TerminateContractGet(OperationContext operation, AuthToken token);

        RevokeRenewContract RevokeRenewContract(OperationContext operation, AuthToken token);

        CancelChangeTariff CancelChangeTariff(OperationContext operation, AuthToken token);

        TerminateContractPut TerminateContractPut(OperationContext operation);

        RevokeRenewContract RevokeRenewContractPut(OperationContext operation);

        CancelChangeTariff CancelChangeTariffPut(OperationContext operation);
    }
}
