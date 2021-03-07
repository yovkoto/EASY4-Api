using Light.Easy.Domain.Shared.Models.Base;

namespace Light.Easy.Domain.Shared.Models
{
    public class Address : BaseModel<string>
    {
        public string street { get; set; }
        public string nr { get; set; }
        public string zip { get; set; }
        public string city { get; set; }

        public string district { get; set; }
    }
}
