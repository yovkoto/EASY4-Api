namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;

    /// <summary>
    /// Represents the validator result.
    /// </summary>
    public sealed class ValidationResult
    {
        /// <summary>
        /// <see cref="IbanValidationResult.Valid"/> if validation succeeded. Otherwise, indicates the reason of failure. 
        /// </summary>
        public IbanValidationResult Result { get; set; }

        /// <summary>
        /// Gets whether validation is successful.
        /// </summary>
        public bool IsValid => this.Result == IbanValidationResult.Valid;

        /// <summary>
        /// Gets the validated IBAN.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets the country info that matches the iban, if any.
        /// </summary>
        public CountryInfo Country { get; set; }
    }
}
