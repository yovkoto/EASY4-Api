namespace Light.Easy.Fibre.BusinessLogic.Abstractions
{
    using Light.Easy.Fibre.Domain.Enumerations;

    public interface IFibreService
    {
        void ProcessWorkBookUpload(WorkBookTypes workBookType, byte[] bytes, out List<string> warnings);
    }
}
