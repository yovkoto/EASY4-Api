namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;

    public class ValidateAddressRequest : OteloBaseRequest
    {
        public ValidateAddressRequest(OperationContext context) : base(context)
        {
            this.Url = $"/address/validate?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Post;
            var m = context.Model as Model.Validation.Address;

            // we assume if the firstname is empty it is a pure validate address
            // needed for availability.check
            if (string.IsNullOrEmpty(m.Firstname))
            {
                m.Firstname = ContainerContext.Current.Configuration.GetProperty(Constants.ConfigurationProperties.DefaultFirstname);
                m.Surname = ContainerContext.Current.Configuration.GetProperty(Constants.ConfigurationProperties.DefaultSurname);
                m.TariffIdentifier = int.Parse(ContainerContext.Current.Configuration.GetProperty(Constants.ConfigurationProperties.DefaultTariff));
            }

            this.Model = m;
        }
    }
}
