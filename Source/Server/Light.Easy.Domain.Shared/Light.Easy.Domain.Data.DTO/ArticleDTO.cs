using Light.Easy.Domain.Data.DTO.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    public class ArticleDTO : BaseModel<string>
    {
        public string NetoPrice { get; set; }
    }
}
