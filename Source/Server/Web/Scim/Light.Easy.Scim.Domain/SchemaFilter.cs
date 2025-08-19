namespace Light.Easy.Scim.Domain
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Microsoft.OpenApi.Models;
    using Newtonsoft.Json;
    using Swashbuckle.AspNetCore.SwaggerGen;

    public class SchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type == typeof(CreateAccountRequest))
            {
                var sample = new
                {
                    Bastun = "Kaun",
                    Int = 500
                };

                var oao = OpenApiAnyFactory.CreateFromJson(JsonConvert.SerializeObject(sample));

                schema.Example = oao;
            }
        }
    }
}
