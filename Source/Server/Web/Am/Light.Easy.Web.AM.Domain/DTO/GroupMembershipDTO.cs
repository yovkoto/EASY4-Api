namespace Light.Easy.Web.AM.Domain.DTO
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class GroupMembershipDTO
    {
        public int? Id { get; set; }

        public int GroupId { get; set; }

        public string Void { get; set; }
    }
}
