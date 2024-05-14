namespace Light.Easy.Essentials.Epos.BusinessLogic
{
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class Parser
    {
        /// <summary>
        /// Will extract automatically the usefull data from an epos reponse.
        /// </summary>
        /// <param name="item">The item being delivered.</param>
        /// <returns>An object <see cref="EposResult"/>.</returns>
        /// <exception cref="EasyException">Exception if not supoorted.</exception>
        public static async Task<EposResult> Process(EposCacheItem item)
        {
            var initiator = Activator.CreateInstance(Type.GetType(item.Request.Type) 
                                                     ?? throw new EasyException(ErrorCodes.Internal.NotSupported));

            if (initiator is IEposModel eposModel)
            {
                return eposModel.Parse(item);
            }

            throw new EasyException(ErrorCodes.Internal.NotSupported);
        }
    }
}
