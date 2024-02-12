namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    public interface IEposService
    {
        void Push(object item);

        void Pop(string eposClientName);
    }
}
