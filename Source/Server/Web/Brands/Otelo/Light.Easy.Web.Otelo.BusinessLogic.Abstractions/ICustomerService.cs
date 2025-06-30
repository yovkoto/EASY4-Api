namespace Light.Easy.Web.Otelo.BusinessLogic.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Response;
    using System;
    using System.Threading.Tasks;

    public interface ICustomerService
    {
        Task<IApiResponse<Mtan>> CreateTanAsync(OperationContext context);

        Task<ProcessDTO> ContinueWithTanAsync(OperationContext context);

        /// <summary>
        /// Will trigger a login on remote system with skip and store the cstomer data in cache.
        /// </summary>
        /// <param name="context">Context holding the login data.</param>
        /// <returns>Dummy response.</returns>
        Task<ContainsError> SkipLoginAsync(OperationContext context);

        Task<ProcessDTO> ContinueSkipAsync(OperationContext context);

        Task<ProcessDTO> LoginAsync(OperationContext context);

        Task<CustomerContractCancellationDTO> GetCustomerContractsAsync(OperationContext operation);

        Task<T> RunWithAuthLocal<T>(OperationContext context, Func<OperationContext, AuthToken, T> runnable);

        Task<T> RunWithAuthDirect<T>(OperationContext context, Func<OperationContext, AuthToken, T> runnable);

        PaymentDTO UpdatePayment(OperationContext operation, AuthToken token);

        PhoneDTO UpdatePhone(OperationContext operation, AuthToken token);

        Task<ProcessDTO> GetCustomerAsync(OperationContext operation);

        EmailConfirmation EmailValidation(OperationContext operation, AuthToken token);

        UpdateEmail UpdateEmail(OperationContext operation, AuthToken token);

        ContractDismissalDTO ContractDismiss(OperationContext operation, AuthToken token);

        ContractTerminateDTO ContractTerminate(OperationContext operation, AuthToken token);

        // Task<bool> SetTerminationCancellation(OperationContext operation, AuthToken token);

        // Task<bool> SetDismissalCancellation(OperationContext operation, AuthToken token);
        EmptyDTO UpdateConsents(OperationContext operation, AuthToken token);

        EmptyDTO CreateTopupSingle(OperationContext operation, AuthToken token);

        EmptyDTO UpdateTopupAuto(OperationContext operation, AuthToken token);

        EmptyDTO DeleteTopupAuto(OperationContext operation, AuthToken token);
    }
}