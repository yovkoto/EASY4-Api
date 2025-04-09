namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Responses.ValidateOrderConstraints
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;

    public class ValidateOrderConstraintsExternalResponse :
        TivanoBrandServiceClientBaseResponse,
        IApiResponse<ValidateOrderConstraintsReponseRaw>,
        IApiAfterApply
    {
        public new ValidateOrderConstraintsReponseRaw Data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
        }
    }

    public class ValidateOrderConstraintsReponseRaw : IContainsError
    {

        public EasyException Error { get; set; }

        public object Context { get; set; }

        public void AppendError(EasyException error)
        {
            Error = error;
        }
    }
}
