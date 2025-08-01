namespace Light.Easy.Srg.Domain.Classes.DTO
{
    public class SRBSignalRMessageWithDataBase : SRBSignalRMessageBase
    {
        public string Data
        {
            get => base.InternalData;
            set => base.InternalData = value;
        }
    }
}
