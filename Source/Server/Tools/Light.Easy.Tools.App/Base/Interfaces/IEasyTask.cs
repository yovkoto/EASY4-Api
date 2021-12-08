namespace Light.Easy.Tools.App.Base.Interfaces
{
    using System.Threading.Tasks;

    public interface IEasyTask
    {
        string Describe();

        Task Execute(string[] args);
    }
}
