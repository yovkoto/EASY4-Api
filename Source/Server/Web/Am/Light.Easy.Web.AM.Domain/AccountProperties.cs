namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Interfaces;

    public class AccountProperties : AccountPropertiesDTO, ILogHistory
    {
        public virtual Account Account { get; set; }
    }
}
