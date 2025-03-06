namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses
{
    public class ValidateOrderConstraintsResponse
    {
        public List<OrderConstraintValidationMessage> ValidationMessages { get; set; }

        public ValidateOrderConstraintsResponse()
        {
            ValidationMessages = new List<OrderConstraintValidationMessage>();
        }
    }
}
