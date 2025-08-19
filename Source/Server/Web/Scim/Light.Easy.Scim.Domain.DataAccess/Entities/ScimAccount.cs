namespace Light.Easy.Scim.Domain.DataAccess.Entities
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ScimAccount : BaseEntityCreatedChanged<int>
    {
        [Required]
        [MaxLength(255)]
        public string U_ID { get; set; }

        [Required]
        [MaxLength(255)]
        public string EXTERNAL_ID { get; set; }

        [Required]
        [MaxLength(64)]
        public string USER_ID { get; set; }

        [Required]
        [MaxLength(64)]
        public string LAST_NAME { get; set; }

        [Required]
        [MaxLength(64)]
        public string FIRST_NAME { get; set; }

        [MaxLength(64)]
        public string MIDDLE_NAME { get; set; }

        [MaxLength(80)]
        public string JOB_TITLE { get; set; }

        [MaxLength(255)]
        public string USER_TYPE { get; set; }

        public bool? ACTIVE { get; set; } // Nullable, optional boolean

        public bool? LOCKED { get; set; }  // Nullable, optional boolean

        public bool? DELETED { get; set; } // Soft deletion, if neededed

        public string PASSWORD { get; set; }

        [MaxLength(255)]
        [EmailAddress]
        public string EMAIL { get; set; }

        [Phone]
        [MaxLength(25)]
        public string PhoneNumber { get; set; }

        [MaxLength(255)]
        [EmailAddress]
        public string MANAGER { get; set; }

        [MaxLength(255)]
        [EmailAddress]
        public string PARTNER_MANAGER { get; set; }

        [MaxLength(64)]
        public string OU_SHORT { get; set; }

        [MaxLength(120)]
        public string OU_LONG { get; set; }

        [MaxLength(64)]
        public string DIVISION { get; set; }

        [MaxLength(64)]
        public string ORGANIZATION { get; set; }

        [MaxLength(64)]
        public string DEPARTMENT { get; set; }

        public virtual ICollection<Membership> Memberships { get; set; }

        public virtual ICollection<AccountProperty> Properties { get; set; }
        public virtual ICollection<ViewSPROCTest> TEST { get; set; }
    }
}
