namespace Light.Easy.Web.AM.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.AM.Domain;

    public interface IPortalAccessRoleRepository : IReadWriteRepository<PortalAccessRoles>
    {
    }
}
