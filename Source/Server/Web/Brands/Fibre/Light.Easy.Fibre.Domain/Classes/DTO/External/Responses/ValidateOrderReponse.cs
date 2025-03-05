namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Responses
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Tivano.Domain.Response;
    using System.Collections.Generic;

    public class ValidateOrderReponse :
        TivanoBrandServiceClientBaseResponse,
        IApiResponse<ValidateOrderReponseRaw>,
        IApiAfterApply
    {
        public new ValidateOrderReponseRaw Data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
        }
    }

    public class ValidateOrderReponseRaw : IContainsError
    {
        public List<Constraint> Constraints { get; set; }

        public EasyException Error { get; set; }

        public object Context { get; set; }

        public void AppendError(EasyException error)
        {
            Error = error;
        }
    }

    public class Constraint
    {
        public string Location { get; set; }
    }
}
