namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Requests
{
    using Light.Easy.Scim.Domain.Classes.Attributes;
    using Swashbuckle.AspNetCore.Annotations;

    [SwaggerSchemaFilter(typeof(SchemaFilter))]
    public class CreateAccountRequest : UpdateAccountRequest
    {
        [CanBeChangedViaPatchMethod]
        public string Password { get; set; }
    }
}
