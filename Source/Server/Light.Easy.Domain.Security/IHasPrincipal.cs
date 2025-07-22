namespace Light.Easy.Domain.Security
{
    public interface IHasPrincipal
    {
        EasyPrincipal Principal { get; set; }
    }
}
