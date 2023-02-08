namespace Light.Easy.Web.Am.Domain.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class UserLoginDTO : UserDTO, IHasDealer
    {
        public DealerDTO Dealer { get; set; }

        public bool? IsSuperuser { get; set; }

        public string GetVoid()
        {
            return VodafoneUsername.Parse(this.Username).Void;
        }
    }

    public interface IHasDealer
    {
        DealerDTO Dealer { get; set; }

        string GetVoid();
    }

    public class DealerDTO : BaseModelSessionContext<string>, IContainsError, IKeyable<string>
    {
        public string Void { get; set; }

        public int Level { get; set; }

        public string Key { get { return this.Void; } set { this.Void = value; } }

        public string RmsId { get; set; }

        public string Vpkn { get; set; }

        public string Fnvoid { get; set; }

        public string UnitySalesId { get; set; }

        public string StatusCode { get; set; }

        public DealerBooking Booking { get; set; }

        public Address Address { get; set; }
    }

    public class DealerBooking
    {
        public bool BookVodafone { get; set; }

        public bool BookOtelo { get; set; }

        public bool BookCable { get; set; }

        public bool BookDsl { get; set; }

        public bool BookTivano { get; set; }

        public bool BookCallya { get; set; }
    }
}
