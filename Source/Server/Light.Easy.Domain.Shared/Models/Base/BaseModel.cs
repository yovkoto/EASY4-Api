namespace Light.Easy.Domain.Shared.Models.Base
{
    using Newtonsoft.Json;

    public class BaseModel<T>
    {
        public T id { get; set; }

        public string name { get; set; }
    }
}
