namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses
{
    using System.Collections.Generic;

    public class ValidateOrderConstraintsResponse
    {
        public List<OrderConstraintValidationMessage> ValidationMessages { get; set; }
        public string ExternalAPIRawErrorText { get; set; }

        public ValidateOrderConstraintsResponse()
        {
            ValidationMessages = new List<OrderConstraintValidationMessage>();
        }
    }
}
