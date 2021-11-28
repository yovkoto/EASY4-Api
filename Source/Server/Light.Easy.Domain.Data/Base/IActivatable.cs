namespace Light.Easy.Domain.Data.Base
{
    public interface IActivatable
    {
        EEntityActiveStatus ActiveStatus { get; set; }
    }
}
