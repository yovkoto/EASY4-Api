using Light.Easy.Domain.Data.DTO.Base;

namespace Light.Easy.Domain.Data.DTO
{
    public class ArticleDTO : BaseModel<string>
    {
        public string NetoPrice { get; set; }
    }
}
