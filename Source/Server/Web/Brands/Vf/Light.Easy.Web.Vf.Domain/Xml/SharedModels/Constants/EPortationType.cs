namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants
{
    public enum EPortationType
    {
        undefined = 0,
        asap = 1,
        contractEnd = 2,
        custom = 3,

        /// <summary>
        /// 2023-07-12 sm for cable
        /// </summary>
        AlreadyCanceled = 11,
        HandInLater = 12,
        NoTerm = 13,
        EndDate = 14
    };
}
