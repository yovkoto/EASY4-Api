namespace Light.Easy.Web.IO.Domain.Temo
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Utils;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class UctDialer : BaseEntityChanged<int>
    {
        [MaxLength(10)]
        public string AgencyShortName { get; set; }

        [MaxLength(36)]
        public string ActivityNo { get; set; }

        [MaxLength(20)]
        public string OccurenceNo { get; set; }

        [MaxLength(12)]
        public string CustomerNumber { get; set; }

        [MaxLength(20)]
        public string SubscriberNumber { get; set; }

        [MaxLength(20)]
        public string CellCode { get; set; }

        // 20230219T230000.000 GMT
        [CsvMap(Format = Defaults.DateTimePlain)]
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

        [CsvMap(Format = Defaults.DateTimePlain)]
        public DateTime CampEndDate { get; set; }

        [CsvMap(Format = Defaults.DateTimePlain)]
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

        [MaxLength(36)]
        public string BPID { get; set; }

        [MaxLength(36)]
        public string AoMTransactionID { get; set; }
    }
}
