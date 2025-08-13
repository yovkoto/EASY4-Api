namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming.Errors
{
    using System.Dynamic;

    public class UIErrorMessageBase
    {
        public string Description { get; set; }

        public ExpandoObject Payload { get; set; }
    }
}
