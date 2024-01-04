namespace Light.Easy.Essentials.Epos.BusinessLogic
{
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class Parser
    {
        public static async Task<EposResult> Process(EposCacheItem item)
        {
            var initiator = Activator.CreateInstance(Type.GetType(item.Request.Type));

            if (initiator is IEposModel)
            {
                return await ((IEposModel)initiator).Parse(item);
            }
            else
            {
                throw new EasyException(ErrorCodes.Internal.NotSupported);
            }
        }
    }
}
