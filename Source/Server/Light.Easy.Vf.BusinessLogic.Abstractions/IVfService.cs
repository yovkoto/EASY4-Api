namespace Light.Easy.Vf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IVfService
    {
        Task<EposRequestItem> GetModelAsync(EasyOperationService service);
    }
}
