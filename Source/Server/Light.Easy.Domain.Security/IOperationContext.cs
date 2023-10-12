namespace Light.Easy.Domain.Security
{
    using Microsoft.AspNetCore.Http;

    public interface IOperationContext
    {
        object Model { get; }

        HttpContext HttpContext { get; set; }
    }
}
