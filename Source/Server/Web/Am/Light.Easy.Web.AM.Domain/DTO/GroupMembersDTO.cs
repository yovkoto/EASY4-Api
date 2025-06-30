namespace Light.Easy.Web.AM.Domain.DTO
{
    using System.Collections.Generic;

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
