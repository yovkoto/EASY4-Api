namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Data.DTO.Base;

    public class Attachment : BaseModelContext<string>
    {
        public string id { get; set; }
    }
}
