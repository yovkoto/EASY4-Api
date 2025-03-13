namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses
{
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses.ValidateOrderConstraints;

    public class OrderConstraintValidationMessage : VOCDetail
    {
        public string UIText { get; set; }
    }
}
