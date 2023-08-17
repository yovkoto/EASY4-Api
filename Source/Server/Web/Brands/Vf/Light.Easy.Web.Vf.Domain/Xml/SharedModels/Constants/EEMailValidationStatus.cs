namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants
{
    public enum EEMailValidationStatus
    {
        Undefined = 0,
        CREATED = 1,
        REMINDED = 2,
        VALIDATED = 4,
        NOT_VALIDATED = 8,
        NO_PROCESS_FOUND = 16
    }
}
