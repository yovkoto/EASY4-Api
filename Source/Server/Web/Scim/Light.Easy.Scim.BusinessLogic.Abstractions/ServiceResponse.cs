public class ServiceResponse
{
    public bool Success { get; set; }
    public string ErrorDetail { get; set; }
    public string CreatedId { get; set; } // For CreateAccountAsync success response
}
