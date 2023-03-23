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
}
