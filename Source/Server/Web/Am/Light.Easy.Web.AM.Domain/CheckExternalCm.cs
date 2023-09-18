namespace Light.Easy.Web.AM.Domain
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;

    public class CheckExternalCm : BaseModelContext<object>, IContainsError
    {
        public string Application { get; set; }

        public string Ip { get; set; }

        public string Token { get; set; }
    }
}
