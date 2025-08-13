namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming.Errors
{
    using System.Dynamic;

    public class UIExceptionDto : UIErrorMessageBase
    {
        public object Exception { get; set; }
    }
}
