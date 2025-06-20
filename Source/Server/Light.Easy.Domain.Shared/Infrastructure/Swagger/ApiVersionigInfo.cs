namespace Light.Easy.Domain.Shared.Infrastructure.Swagger
{
    using System.Collections.Generic;

    public class ApiVersionigInfo
    {
        public string JsonRoute { get; set; }

        public List<ApiVersion> Versions { get; set; }
    }
}
