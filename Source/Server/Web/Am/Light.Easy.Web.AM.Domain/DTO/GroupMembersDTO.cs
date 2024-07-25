namespace Light.Easy.Web.AM.Domain.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class GroupMembersDTO
    {
        public GroupMembersDTO() { }

        public GroupMembersDTO(IEnumerable<string> members)
        {
            this.Members = members;
        }

        public IEnumerable<string> Members { get; set; }
    }
}
