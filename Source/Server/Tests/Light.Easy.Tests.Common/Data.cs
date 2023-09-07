namespace Light.Easy.Tests.Common
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.AM.Domain.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Data
    {
        public static class Global
        {
            public static UserDetails UserDetails = new UserDetails()
            {
                Ip = "123.123.123.123",
                Browser = "Easy tests"
            };
        }

        public static class Default
        {
            public static AccountDTO Account = new AccountDTO()
            {
                Id = "99999999"
            };

            public static UserDTO User = new UserDTO()
            {
                Username = "99999999-021",
                Password = "$$Stevo76"
            };

            public static UserLoginRequest Login = new UserLoginRequest()
            {
                Username = User.Username,
                Password = User.Password,
                Details = Global.UserDetails
            };
        }
    }
}
