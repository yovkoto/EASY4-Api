namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    public class UpdateEmail : BaseModelContext<string>, IContainsError
    {
        public string Msisdn { get; set; }

        public string Email { get; set; }
    }
}
