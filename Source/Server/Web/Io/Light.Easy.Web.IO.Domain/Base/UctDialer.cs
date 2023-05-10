namespace Light.Easy.Web.IO.Domain.Base
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class UctDialer : BaseEntityNameKeyActive<int>
    {
        [MaxLength(10)]
        public string AgencyShortName { get; set; }
        [MaxLength(36)]
        public string ActivityNo { get; set; }
        [MaxLength(12)]
        public string CustomerNumber { get; set; }
        [MaxLength(20)]
        public string SubscriberNumber { get; set; }
        [MaxLength(20)]
        public string CellCode { get; set; }

        //20230219T230000.000 GMT
        public DateTime ExtractDate { get; set; }
        [MaxLength(15)]
        public string CampCode { get; set; }
        [MaxLength(30)]
        public string Salutation { get; set; }
        [MaxLength(30)]
        public string NameTitle { get; set; }
        [MaxLength(60)]
        public string AddtionalTitle { get; set; }
        [MaxLength(32)]
        public string FirstName { get; set; }
        [MaxLength(30)]
        public string LastName { get; set; }
        [MaxLength(30)]
        public string LastOrBusinessName2 { get; set; }
        [MaxLength(30)]
        public string LastOrBusinessName3 { get; set; }
        [MaxLength(20)]
        public string ContactInfo { get; set; }

        public DateTime CampEndDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        [MaxLength(10)]
        public string Command { get; set; }
        [MaxLength(50)]
        public string DispositionCode { get; set; }
        [MaxLength(10)]
        public string Topic { get; set; }
        [MaxLength(64)]
        public string Skill { get; set; }
        [MaxLength(64)]
        public string CallingList { get; set; }
        [MaxLength(50)]
        public string Sort1 { get; set; }
        [MaxLength(50)]
        public string Sort2 { get; set; }
        [MaxLength(50)]
        public string Sort3 { get; set; }
        [MaxLength(50)]
        public string Sort4 { get; set; }
        [MaxLength(50)]
        public string Sort5 { get; set; }

    }
}
