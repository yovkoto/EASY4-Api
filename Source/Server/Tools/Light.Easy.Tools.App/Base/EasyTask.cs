namespace Light.Easy.Tools.App.Base
{
    using System.Threading.Tasks;

    public abstract class EasyTask : Interfaces.IEasyTask
    {
        public abstract string Describe();

        public abstract Task Execute(string[] args);
    }
}
