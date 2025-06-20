using System;
using System.Runtime.CompilerServices;
using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses;

namespace Light.Easy.Scim.BusinessLogic
{

    public static class ScimExtensions
    {

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ScimServiceResponse ToScimServiceResponse(this Exception ex)
        {
            return new ScimServiceResponse
            {
                Success = false,
                ErrorDetail = ex.Message,
                ExceptionType = ex.GetType().Name,
                StackTrace = ex.StackTrace
            };
        }
    }
}
