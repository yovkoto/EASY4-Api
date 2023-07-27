namespace Light.Easy.Web.AM.Abstractions
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;

    public interface IPortalAccessRoleRepository : IReadWriteRepository<PortalAccessRoles>
    {
    }
}
