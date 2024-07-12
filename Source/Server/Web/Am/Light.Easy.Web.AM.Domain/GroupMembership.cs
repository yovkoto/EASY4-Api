namespace Light.Easy.Web.AM.Domain
{
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore.Metadata.Internal;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class GroupMembership
    {
        [ForeignKey(nameof(Group))]
        public Guid GroupId { get; set; }

        public Group Group { get; set; }

        public string Void { get; set; }
    }
}
