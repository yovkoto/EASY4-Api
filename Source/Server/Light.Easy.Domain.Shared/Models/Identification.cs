namespace Light.Easy.Domain.Shared.Models
{
    using System;

    /// <summary>
    /// This class will be used to idetify a customer ordering products etc.
    /// </summary>
    public class Identification
    {
        /// <summary>
        /// Represents the number of the ID card or passport
        /// </summary>
        public string number { get; set; }

        /// <summary>
        /// For german residents its nortmal the name of the city where the idcard was issued
        /// </summary>
        public string authority { get; set; }

        public string medium { get; set; }

        public string nationality { get; set; }

        public DateTime? validTo { get; set; }

        public DateTime? validFrom { get; set; }

        public string identPerson { get; set; }
    }
}
