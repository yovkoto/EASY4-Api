namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Shared.Models.Base;
    using System.Collections.Generic;

    public class Tree : BaseModel<string>
    {
        public List<Tree> Children { get; set; }
    }
}
