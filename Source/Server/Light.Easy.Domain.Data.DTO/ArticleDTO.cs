namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.DTO.Base;

    public class ArticleDTO : BaseModel<string>
    {
        public string NetoPrice { get; set; }
    }
}
