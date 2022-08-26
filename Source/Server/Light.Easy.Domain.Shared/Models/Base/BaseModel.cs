namespace Light.Easy.Domain.Shared.Models.Base
{
    public class BaseModel<T>
    {
        public T Id { get; set; }

        public string Name { get; set; }

    }
}
