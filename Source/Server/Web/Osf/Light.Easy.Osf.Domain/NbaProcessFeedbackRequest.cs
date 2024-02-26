namespace Light.Easy.Osf.Domain
{
    using Light.Easy.Domain.Common.Interfaces;
    using System.ComponentModel.DataAnnotations;

    public class NbaProcessFeedbackRequest : IAutoValidate
    {
        [Required]
        public string NbaId { get; set; }

        [Required]
        public string Msisdn { get; set; }

        [Required]
        public string Outcome { get; set; }
    }
}
