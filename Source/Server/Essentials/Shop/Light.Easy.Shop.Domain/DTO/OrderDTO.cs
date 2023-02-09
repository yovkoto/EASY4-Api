namespace Light.Easy.Shop.Domain.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Base;

    public class OrderDTO : BaseModel<int>, IHasVoid
    {
        public string Void { get; set; }

        public int StatusId { get; set; }

        public Address Address { get; set; }
    }
}
