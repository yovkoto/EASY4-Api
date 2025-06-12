namespace Light.Easy.Scim.Domain.Classes.DTO.External.Responses.ValidateOrderConstraints
{
    public class VOCError
    {
        public string? Code { get; set; }
        public VOCDetail[]? Details { get; set; }
        public string? Text { get; set; }
    }
}
