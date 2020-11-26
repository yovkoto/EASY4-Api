using Light.Easy.Core.Domain;
using Light.Easy.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Store.Domain
{
    [Table("StoreOptionMap")]
    public class OptionMap : BaseEntity<int>
    {
        public int productHardwareId { get; set; }

        public virtual ProductHardware productHardware { get; set; }

        public int optionId { get; set; }
        public virtual Option option { get; set; }

        public int businessCaseId { get; set; }

        public int activationTypeId { get; set; }

        public bool? mandatory { get; set; }

        public bool? available { get; set; }

        [NotMapped]
        public EBusinessCase businessCase {
            get {
                return (EBusinessCase)this.businessCaseId;
            }
            set {
                this.businessCaseId = (int)value;
            }
        }

        [NotMapped]
        public EActivationType activationType
        {
            get
            {
                return (EActivationType)this.activationTypeId;
            }
            set
            {
                this.activationTypeId = (int)value;
            }
        }
    }
}
