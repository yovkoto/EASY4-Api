namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming.Errors
{
    using System.Dynamic;

    public class UIExceptionDto : UIErrorMessageBase
    {
        public ExpandoObject Exception { get; set; }
    }
}
