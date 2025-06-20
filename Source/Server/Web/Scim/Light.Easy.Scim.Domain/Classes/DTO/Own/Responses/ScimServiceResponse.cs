namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses
{
    public class ScimServiceResponse
    {
        public bool Success { get; set; }
        public string ErrorDetail { get; set; }
        public string CreatedName { get; set; }
        public string CreatedId { get; set; }
        public string ExceptionType { get; set; }
        public string StackTrace { get; set; }
    }
}