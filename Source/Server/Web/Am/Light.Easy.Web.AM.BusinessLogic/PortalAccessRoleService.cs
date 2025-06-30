namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class PortalAccessRoleService : IPortalAccessRoleService
    {
        private readonly IPortalAccessRoleRepository mainRepository;

        public PortalAccessRoleService(IPortalAccessRoleRepository mainRepository)
        {
            this.mainRepository = mainRepository;
        }

        public async Task<PortalAccessRoles> Add(PortalAccessRoles entity) => await this.mainRepository.Add(entity);

        public Task<IEnumerable<PortalAccessRoles>> AddRange(IEnumerable<PortalAccessRoles> entities) => throw new NotImplementedException();

        public void Clear() => throw new NotImplementedException();

        public async Task<IEnumerable<PortalAccessRoles>> Get() => await this.mainRepository.Get();

        public Task<PortalAccessRoles> GetByKey(params object[] keyValues) => throw new NotImplementedException();

        public Task Remove(PortalAccessRoles entity) => throw new NotImplementedException();

        public Task RemoveByKey(params object[] keyValues) => throw new NotImplementedException();

        public Task Update(PortalAccessRoles entity) => throw new NotImplementedException();
    }
}
