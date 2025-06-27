namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Responses
{
    using Light.Easy.Srg.Domain.Classes.DTO.External.Responses.ValidateOrderConstraints;

    public class OrderConstraintValidationMessage : VOCDetail
    {
        public string UIText { get; set; }
    }
}
