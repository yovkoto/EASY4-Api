namespace Light.Easy.Shop.Domain.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;

    public class OrderDTO : BaseModelSessionContext<int>, IContainsError, IHasVoid
    {
        public string Void { get; set; }

        public int StatusId { get; set; }

        public Address Address { get; set; }
    }
}
