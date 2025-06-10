namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using Light.Easy.Scim.Domain.Enumerations;

    public interface IScimService
    {
        void ProcessWorkBookUpload(WorkBookTypes workBookType, byte[] bytes, out List<string> warnings);
    }
}
