namespace Light.Easy.Fraud.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Text;

    public class PasswordMask
    {
        [Required]
        public string Brand { get; set; }

        [Required]
        /// <summary>
        /// Will represent the msisdn of a vf user.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Thew one who tries to login with the customer.
        /// </summary>
        public string Creator { get; set; }

        public string Password { get; set; }

        public string Mask { get; set; }
    }
}
