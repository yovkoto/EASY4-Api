namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Requests
{
    using Light.Easy.Scim.Domain.Classes.Attributes;

    public class CreateAccountRequest : UpdateAccountRequest
    {
        [CanBeChangedViaPatchMethod]
        public string Password { get; set; }
    }
}
