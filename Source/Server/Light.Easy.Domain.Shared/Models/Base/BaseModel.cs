using Light.Easy.Domain.Common.Enums;

namespace Light.Easy.Domain.Shared.Models.Base
{
    public class BaseModel<T>
    {
        public T Id { get; set; }

        public string Name { get; set; }

        //public string BrandKey { get; set; }

        //public string OsfKey { get; set; }

        //public string BusinessUnitId { get; set; }

        //public string Category { get; set; }

        //public bool IsHardware { get; set; }

        //public string PartyId { get; set; }

        //public string serviseLineId { get; set; }

        //public string tariff { get; set; }

        //public EActivationType ActivationType { get; set; }
    }
}
