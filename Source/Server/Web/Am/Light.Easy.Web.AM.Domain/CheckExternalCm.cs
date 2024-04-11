namespace Light.Easy.Web.AM.Domain
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System.Collections.Generic;

    public class CheckExternalCm : BaseModelContext<object>, IContainsError
    {
        public List<int> UserAccounts { get; set; }
    }
}
