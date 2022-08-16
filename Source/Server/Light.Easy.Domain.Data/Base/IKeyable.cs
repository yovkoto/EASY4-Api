namespace Light.Easy.Domain.Data.Base
{
    public interface IKeyable<T>
    {
        T Key { get; set; }
    }
}
