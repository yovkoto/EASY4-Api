namespace Light.Easy.Osf.Domain.ServicePin
{
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Osf.Domain.Base;

    /// <summary>
    /// This model will be used to validate 2-6 input against the rewmote api.
    /// </summary>
    public class ValidateRequest : BaseOsfRequestModel
    {
        public IndexValueModel[] PartialPin { get; set; }
    }
}
