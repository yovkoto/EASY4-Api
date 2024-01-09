namespace Light.Easy.Domain.Shared.Models.Base
{
    /// <summary>
    /// Id + Name model.
    /// </summary>
    /// <typeparam name="T">Represents the type of the Id property.</typeparam>
    public class BaseModel<T>
    {
        public T Id { get; set; }

        public string Name { get; set; }
    }
}
