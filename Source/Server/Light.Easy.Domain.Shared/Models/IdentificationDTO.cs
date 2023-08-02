namespace Light.Easy.Domain.Shared.Models
{
    using System;

    /// <summary>
    /// This class will be used to idetify a customer ordering products etc.
    /// </summary>
    public class IdentificationDTO
    {
        /// <summary>
        /// Represents the number of the ID card or passport
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// For german residents its nortmal the name of the city where the idcard was issued
        /// </summary>
        public string Authority { get; set; }

        public string Medium { get; set; }

        public string Nationality { get; set; }

        public DateTime? ValidTo { get; set; }

        public DateTime? ValidFrom { get; set; }

        public string IdentPerson { get; set; }
    }
}
