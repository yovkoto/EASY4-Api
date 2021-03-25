namespace Light.Easy.Domain.Shared.Models.Base
{
    public class BaseModel<T>
    {
        public T id { get; set; }

        public string name { get; set; }
    }
}
