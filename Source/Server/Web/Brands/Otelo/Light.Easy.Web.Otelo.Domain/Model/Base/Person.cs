
namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class Person : BaseModelContext<string>, IContainsError
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EGender Gender { get; set; }

        [JsonProperty("academic_title")]
        public string AcademicTitle { get; set; }

        [JsonProperty("first_name")]
        public string Firstname { get; set; }

        [JsonProperty("last_name")]
        public string Surname { get; set; }

        [JsonProperty("birth_date")]
        public string BirthDate { get; set; }
    }
}
