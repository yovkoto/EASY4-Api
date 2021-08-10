namespace Light.Easy.Brand.Abstractions
{
    using System.Threading.Tasks;

    public interface IContractManager
    {
        Task Run<T>(T obj, string url);
    }
}
