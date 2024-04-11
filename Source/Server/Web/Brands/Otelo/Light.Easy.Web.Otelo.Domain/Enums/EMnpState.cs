namespace Light.Easy.Web.Otelo.Domain.Enums
{
    // https://lightds.atlassian.net/browse/LDEV-474
    // This is for mapping the mnp_status to german sentences 
    // the mapping is happening from the all_structures table in sql1/sql2 database
    public enum EMnpState
    {
        PORTING_STARTED,
        PORTING_IN_PROGRESS,
        PORTING_NEGOTIATION_SENT,
        PORTING_ERROR,
        PORTING_NEGOTIATIONS_COMPLETED,
        PORTING_REQUEST_SENT_SUCCESSFULLY,
        PORTING_COMPLETED,
        PORTING_CANCELLED
    }
}
