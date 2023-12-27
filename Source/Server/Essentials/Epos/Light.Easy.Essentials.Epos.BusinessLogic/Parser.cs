namespace Light.Easy.Essentials.Epos.BusinessLogic
{
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Parser
    {
        public static EposResult Process(EposCacheItem item)
        {
            var initiator = Activator.CreateInstance(Type.GetType(item.Request.Type));

            if (initiator is IEposModel)
            {

            }
            else
            { 
                
            }

            return null;
        }
    }
}
