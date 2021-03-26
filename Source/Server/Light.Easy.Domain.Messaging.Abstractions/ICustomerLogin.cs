namespace Light.Easy.Domain.Messaging.Abstractions
{
    using Light.Easy.Domain.Security;

    public interface ICustomerLoginRequest
    {
        OperationContext context { get; set; }
    }

    public interface ICustomerLoginResponse
    {
    }
}
